using System.Collections.Concurrent;
using System.Diagnostics;
using Hma.DemoCommon;
using Hma.Maths;

namespace Hma.InitializationDemo;

/// <summary>
/// Этап вычислительного эксперимента: сравнение 5 стратегий инициализации начальной популяции
/// (DE-RI, DE-OP, DE-CM, DE-DU и DE-MH на основе <see cref="PopulationInitializer"/>)
/// при одинаковом эволюционном алгоритме DE/rand/1/bin на 5 тестовых функциях (D = 30).
/// </summary>
public sealed class Stage(int numberOfRuns = 30)
{
    private const int Dimensions = 30;
    private const int PopulationSize = 250;
    private const double CrossoverProbability = 0.90;
    private const double DifferentialWeight = 0.80;

    private readonly int _numberOfRuns = Math.Max(1, numberOfRuns);

    /// <summary>
    /// Выполнение всех независимых прогонов по 5 тестовым функциям и 5 стратегиям инициализации.
    /// </summary>
    public Result Run()
    {
        Console.WriteLine("==========================================================================================");
        Console.WriteLine($"  ЭТАП 1: ТЕСТИРОВАНИЕ ИНИЦИАЛИЗАЦИИ DE (D = {Dimensions}, N = {PopulationSize}, прогонов = {_numberOfRuns})");
        Console.WriteLine("==========================================================================================");

        var testFunctions = new (Func<IFitnessFunction> Factory, double Lower, double Upper, string DomainStr)[]
        {
            (() => new RastriginFunction(-5.12, 5.12), -5.12, 5.12, "[-5.12, 5.12]"),
            (() => new GriewankFunction(-600.0, 600.0), -600.0, 600.0, "[-600, 600]"),
            (() => new QingFunction(-500.0, 500.0), -500.0, 500.0, "[-500, 500]"),
            (() => new RosenbrockFunction(-30.0, 30.0), -30.0, 30.0, "[-30, 30]"),
            (() => new SchwefelFunction(-500.0, 500.0), -500.0, 500.0, "[-500, 500]")
        };

        var initializers = new (string Name, Func<SearchSpace, int, IFitnessFunction, Population> Generator)[]
        {
            ("DE-RI", Initializer.GenerateRandomPopulation),
            ("DE-OP", Initializer.GenerateOppositionPopulation),
            ("DE-CM", Initializer.GenerateChaoticPopulation),
            ("DE-DU", Initializer.GenerateDiagonalUniformPopulation),
            ("DE-MH", GenerateMetropolisPopulation)
        };

        var rawRunRecords = new ConcurrentBag<RawRunRecord>();
        var summaryResults500 = new Dictionary<string, Dictionary<string, MethodSummaryStat>>();
        var summaryResults1000 = new Dictionary<string, Dictionary<string, MethodSummaryStat>>();
        var summaryResults1500 = new Dictionary<string, Dictionary<string, MethodSummaryStat>>();

        foreach (var (funcFactory, lower, upper, domainStr) in testFunctions)
        {
            var sampleFunc = funcFactory();
            var funcName = sampleFunc.Name;
            Console.WriteLine($"\n>>> Функция: {funcName} ({domainStr}) <<<");

            summaryResults500[funcName] = new Dictionary<string, MethodSummaryStat>();
            summaryResults1000[funcName] = new Dictionary<string, MethodSummaryStat>();
            summaryResults1500[funcName] = new Dictionary<string, MethodSummaryStat>();

            foreach (var (methodName, initGenerator) in initializers)
            {
                Console.Write($"  [RUN] {methodName,-8} ({_numberOfRuns} прогонов)... ");
                var sw = Stopwatch.StartNew();

                var runs500 = new double[_numberOfRuns];
                var runs1000 = new double[_numberOfRuns];
                var runs1500 = new double[_numberOfRuns];

                Parallel.For(0, _numberOfRuns, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, runIdx =>
                {
                    var func = funcFactory();
                    var settings = new Settings
                    {
                        PopulationSize = PopulationSize,
                        MaxGenerations = 1500,
                        CrossoverProbability = CrossoverProbability,
                        DifferentialWeight = DifferentialWeight,
                        SearchSpace = new SearchSpace(Dimensions, lower, upper)
                    };

                    var initialPop = initGenerator(settings.SearchSpace, PopulationSize, func);
                    var deHyperparameters = new DeRoundBinHyperparameters(settings.SearchSpace, settings.DifferentialWeight, settings.CrossoverProbability);
                    var evolutionist = new DeRoundBindEvolutionaryAlgorithm(deHyperparameters);

                    var res = RunClassicDe(settings, func, initialPop, evolutionist);
                    var hist = res.FitnessHistory;

                    var f500 = hist.Count > 500 ? hist[500] : hist[^1];
                    var f1000 = hist.Count > 1000 ? hist[1000] : hist[^1];
                    var f1500 = hist.Count > 1500 ? hist[1500] : hist[^1];

                    runs500[runIdx] = f500;
                    runs1000[runIdx] = f1000;
                    runs1500[runIdx] = f1500;

                    rawRunRecords.Add(new RawRunRecord(funcName, methodName, runIdx + 1, f500, f1000, f1500));
                });

                sw.Stop();
                summaryResults500[funcName][methodName] = CalculateStats(runs500);
                summaryResults1000[funcName][methodName] = CalculateStats(runs1000);
                summaryResults1500[funcName][methodName] = CalculateStats(runs1500);

                Console.WriteLine($"готово за {sw.Elapsed.TotalSeconds:F2} с");
            }
        }

        var methodHeaders = initializers.Select(i => i.Name).ToArray();
        var functionNames = testFunctions.Select(tf => tf.Factory().Name).ToArray();

        return new Result(
            Dimensions,
            PopulationSize,
            _numberOfRuns,
            functionNames,
            methodHeaders,
            summaryResults500,
            summaryResults1000,
            summaryResults1500,
            rawRunRecords.ToList());
    }

    private static Population GenerateMetropolisPopulation(SearchSpace searchSpace, int size, IFitnessFunction func)
    {
        var settings = new Settings
        {
            PopulationSize = size,
            SearchSpace = searchSpace
        };
        var initializer = new PopulationInitializer(settings, func);
        return initializer.Initialize();
    }

    private static AlgorithmResult RunClassicDe(
        Settings settings,
        IFitnessFunction func,
        Population initialPop,
        IEvolutionaryAlgorithm evolutionist)
    {
        var sw = Stopwatch.StartNew();
        IReadOnlyList<Individual> currentIndividuals = initialPop.Individuals;
        var best = initialPop.BestIndividual;
        var history = new List<double>(settings.MaxGenerations + 1) { best.Fitness };

        for (var g = 1; g <= settings.MaxGenerations; g++)
        {
            currentIndividuals = evolutionist.Evolve(currentIndividuals, 1, func.Evaluate);
            var genBest = currentIndividuals.MinBy(ind => ind.Fitness)!;
            if (genBest.Fitness < best.Fitness)
                best = genBest;

            history.Add(best.Fitness);
        }

        sw.Stop();
        return new AlgorithmResult
        {
            Solution = best,
            FitnessHistory = history.ToArray(),
            GenerationCount = settings.MaxGenerations,
            ExecutionTime = sw.ElapsedMilliseconds,
            FunctionEvaluations = func.FunctionEvaluations
        };
    }

    private static MethodSummaryStat CalculateStats(double[] values)
    {
        if (values.Length == 0)
            return new MethodSummaryStat(0.0, 0.0);

        var av = values.Average();
        if (values.Length == 1)
            return new MethodSummaryStat(av, 0.0);

        var sumSq = values.Sum(v => (v - av) * (v - av));
        var sd = Math.Sqrt(sumSq / (values.Length - 1));
        return new MethodSummaryStat(av, sd);
    }
}
