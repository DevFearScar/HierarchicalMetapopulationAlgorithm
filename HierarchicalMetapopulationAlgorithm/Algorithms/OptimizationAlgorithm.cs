using System.Diagnostics;

namespace Hma;

/// <summary>
/// Мультипопуляционный алгоритм оптимизации многомерных функций (МПА).
/// Выполняет инициализацию начальной популяции, итеративную кластеризацию,
/// параллельную локальную эволюцию по каждому кластеру и рассеяние застойных кластеров.
/// </summary>
public sealed class OptimizationAlgorithm(
    Settings settings,
    IFitnessFunction fitnessFunction,
    IHierarchicalClusterer clusterer,
    IEvolutionaryAlgorithm evolutionaryAlgorithm)
{
    private readonly Settings _settings = settings ?? throw new ArgumentNullException(nameof(settings));

    private readonly IFitnessFunction _fitnessFunction = fitnessFunction ?? throw new ArgumentNullException(nameof(fitnessFunction));

    private readonly IEvolutionaryAlgorithm _evolutionaryAlgorithm = evolutionaryAlgorithm ?? throw new ArgumentNullException(nameof(evolutionaryAlgorithm));

    private readonly PopulationInitializer _populationInitializer = new(settings, fitnessFunction);

    private readonly HierarchicalStructurizer _hierarchicalStructurizer = new(settings, clusterer);

    private readonly CognitiveMutator _cognitiveMutator = new(settings, fitnessFunction, evolutionaryAlgorithm);

    /// <summary>
    /// Запуск основного итерационного цикла мультипопуляционного алгоритма оптимизации.
    /// </summary>
    /// <param name="onProcessResult">Необязательный обратный вызов для контекстного мониторинга этапов выполнения.</param>
    /// <returns>Результат оптимизации с найденным решением и историей сходимости.</returns>
    public AlgorithmResult Run(Action<IProcessResult>? onProcessResult = null)
    {
        var stopwatch = Stopwatch.StartNew();
        var population = _populationInitializer.Initialize();
        var fitnessHistory = new List<double> { population.BestIndividual.Fitness };

        var totalCycles = _settings.ClusterGenerations;
        var bestSolution = population.BestIndividual;

        for (var cycle = 1; cycle <= totalCycles; cycle++)
        {
            var structureResult = _hierarchicalStructurizer.Build(population);
            structureResult.Cycle = cycle;
            onProcessResult?.Invoke(structureResult);

            var mutationResult = _cognitiveMutator.Mutate(population, structureResult.Clusters);
            mutationResult.Cycle = cycle;
            onProcessResult?.Invoke(mutationResult);

            population = mutationResult.ResultPopulation;

            if (mutationResult.Clusters.Count > 0)
            {
                var cycleBest = mutationResult.Clusters.MinBy(c => c.BestIndividual.Fitness)!.BestIndividual;
                if (cycleBest.Fitness < bestSolution.Fitness)
                    bestSolution = cycleBest;
            }
            else if (population.BestIndividual.Fitness < bestSolution.Fitness)
                bestSolution = population.BestIndividual;

            fitnessHistory.Add(bestSolution.Fitness);
        }

        stopwatch.Stop();

        var totalGenerations = _settings.ClusterGenerations * _settings.EvolutionGenerations;

        return new AlgorithmResult
        {
            Solution = bestSolution,
            FitnessHistory = fitnessHistory.ToArray(),
            GenerationCount = totalGenerations,
            ExecutionTime = stopwatch.ElapsedMilliseconds,
            FunctionEvaluations = _fitnessFunction.FunctionEvaluations
        };
    }
}