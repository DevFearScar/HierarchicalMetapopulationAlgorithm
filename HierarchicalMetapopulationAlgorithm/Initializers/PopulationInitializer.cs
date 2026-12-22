namespace Hma;

/// <summary>
/// Компонент инициализации начальной популяции решений на основе правила Метрополиса (DE-MH).
/// Решение-кандидат формируется возмущением текущего решения нормальным распределением: y = x_k + N(0, 1)
/// и принимается с вероятностью exp(-(f(y) - f(x_k)) / T).
/// </summary>
internal sealed class PopulationInitializer(
    Settings settings,
    IFitnessFunction fitnessFunction)
{
    private readonly Settings _settings = settings ?? throw new ArgumentNullException(nameof(settings));

    private readonly IFitnessFunction _fitnessFunction = fitnessFunction ?? throw new ArgumentNullException(nameof(fitnessFunction));

    /// <summary>
    /// Генерация начальной популяции решений заданного размера.
    /// </summary>
    /// <returns>Инициализированная популяция особей.</returns>
    public Population Initialize()
    {
        var targetSize = _settings.PopulationSize;
        var searchSpace = _settings.SearchSpace;
        var initialList = new List<Individual>(targetSize);

        var firstPosition = searchSpace.GenerateRandomPosition();
        var firstFitness = EvaluateFitness(firstPosition);
        initialList.Add(new Individual(firstPosition, firstFitness));

        while (initialList.Count < targetSize)
        {
            var previous = initialList[^1];
            var candidatePosition = StochasticsUtility.MutateWithNormalDistribution(previous.Position);
            candidatePosition = searchSpace.Clamp(candidatePosition);
            var candidateFitness = EvaluateFitness(candidatePosition);

            var acceptanceProbability = StochasticsUtility.CalculateAcceptanceProbability(previous.Fitness, candidateFitness);
            var randomThreshold = StochasticsUtility.NextDouble();

            if (randomThreshold < acceptanceProbability)
                initialList.Add(new Individual(candidatePosition, candidateFitness));
        }

        return new Population(initialList.ToArray());
    }

    /// <summary>
    /// Вычисление значения целевой функции с проверкой на неотрицательность.
    /// </summary>
    private double EvaluateFitness(IReadOnlyList<double> position)
    {
        var fitness = _fitnessFunction.Evaluate(position);
        if (fitness < 0.0)
            throw new InvalidOperationException(
                $"Значение целевой функции не может быть отрицательным (получено: {fitness}). " +
                "Функция оптимизации должна быть неотрицательной и стремиться к нулю.");

        return fitness;
    }
}
