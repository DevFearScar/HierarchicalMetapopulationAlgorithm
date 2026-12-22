namespace Hma.InitializationDemo;

/// <summary>
/// Классические стратегии инициализации начальной популяции для сравнительного анализа с HMA-MH:
/// равномерная случайная (DE-RI), оппозиционная (DE-OP), хаотическая (DE-CM) и диагональная квазиравномерная (DE-DU).
/// </summary>
public static class Initializer
{
    /// <summary>
    /// Равномерная случайная инициализация (Random Initialization, DE-RI).
    /// </summary>
    public static Population GenerateRandomPopulation(SearchSpace searchSpace, int size, IFitnessFunction func)
    {
        var inds = new Individual[size];
        for (var i = 0; i < size; i++)
        {
            var pos = searchSpace.GenerateRandomPosition();
            inds[i] = new Individual(pos, func.Evaluate(pos));
        }

        return new Population(inds);
    }

    /// <summary>
    /// Оппозиционная инициализация (Opposition-Based Learning, DE-OP).
    /// Генерирует N случайных особей и N зеркально противоположных, отбирая N лучших.
    /// </summary>
    public static Population GenerateOppositionPopulation(SearchSpace searchSpace, int size, IFitnessFunction func)
    {
        var pool = new List<Individual>(size * 2);
        var dim = searchSpace.Dimensions;

        for (var i = 0; i < size; i++)
        {
            var pos = searchSpace.GenerateRandomPosition();
            pool.Add(new Individual(pos, func.Evaluate(pos)));

            var opPos = new double[dim];
            for (var d = 0; d < dim; d++)
            {
                var b = searchSpace.Bounds[d];
                opPos[d] = b.Min + b.Max - pos[d];
            }

            var opClamped = searchSpace.Clamp(opPos);
            pool.Add(new Individual(opClamped, func.Evaluate(opClamped)));
        }

        var top = pool.OrderBy(ind => ind.Fitness).Take(size).ToArray();
        return new Population(top);
    }

    /// <summary>
    /// Хаотическая инициализация на основе логистического отображения (Chaotic Map, DE-CM).
    /// </summary>
    public static Population GenerateChaoticPopulation(SearchSpace searchSpace, int size, IFitnessFunction func)
    {
        var dim = searchSpace.Dimensions;
        var inds = new Individual[size];

        var z = StochasticsUtility.NextDouble();
        while (z is <= 0.0 or >= 1.0 or 0.25 or 0.50 or 0.75)
            z = StochasticsUtility.NextDouble();

        for (var i = 0; i < size; i++)
        {
            var pos = new double[dim];
            for (var d = 0; d < dim; d++)
            {
                z = 4.0 * z * (1.0 - z);
                var b = searchSpace.Bounds[d];
                pos[d] = b.Min + z * (b.Max - b.Min);
            }

            var clamped = searchSpace.Clamp(pos);
            inds[i] = new Individual(clamped, func.Evaluate(clamped));
        }

        return new Population(inds);
    }

    /// <summary>
    /// Диагональная квазиравномерная инициализация (Diagonal Uniform, DE-DU).
    /// </summary>
    public static Population GenerateDiagonalUniformPopulation(SearchSpace searchSpace, int size, IFitnessFunction func)
    {
        var dim = searchSpace.Dimensions;
        var inds = new Individual[size];
        var denom = Math.Max(1, size - 1);

        for (var i = 0; i < size; i++)
        {
            var alpha = (double)i / denom;
            var pos = new double[dim];

            for (var d = 0; d < dim; d++)
            {
                var b = searchSpace.Bounds[d];
                var frac = d % 2 == 0 ? alpha : 1.0 - alpha;
                pos[d] = b.Min + frac * (b.Max - b.Min);
            }

            var clamped = searchSpace.Clamp(pos);
            inds[i] = new Individual(clamped, func.Evaluate(clamped));
        }

        return new Population(inds);
    }
}
