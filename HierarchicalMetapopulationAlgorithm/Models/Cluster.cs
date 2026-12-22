namespace Hma;

/// <summary>
/// Неизменяемый кластер особей в пространстве решений.
/// Все характеристики (плотность, геометрический центр, приспособленность) рассчитываются один раз при создании экземпляра.
/// </summary>
public sealed record Cluster
{
    /// <summary>
    /// Инициализация кластера с предварительным расчетом всех характеристик.
    /// </summary>
    /// <param name="individuals">Массив особей, входящих в кластер.</param>
    /// <param name="totalPopulationSize">Общий размер популяции для вычисления плотности кластера.</param>
    public Cluster(Individual[] individuals, int totalPopulationSize)
    {
        ArgumentNullException.ThrowIfNull(individuals);
        if (individuals.Length == 0)
            throw new ArgumentException("Кластер не может быть пустым.", nameof(individuals));

        if (totalPopulationSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalPopulationSize), "Общий размер популяции должен быть строго больше нуля.");

        Individuals = individuals;
        TotalPopulationSize = totalPopulationSize;
        Density = (double)individuals.Length / totalPopulationSize;
        Center = CalculateCenter(individuals);

        var best = individuals[0];
        var worst = individuals[0];
        var sum = 0.0;

        for (var i = 0; i < individuals.Length; i++)
        {
            var ind = individuals[i];
            if (ind.Fitness < best.Fitness)
                best = ind;

            if (ind.Fitness > worst.Fitness)
                worst = ind;

            sum += ind.Fitness;
        }

        BestIndividual = best;
        WorstIndividual = worst;
        AverageFitness = sum / individuals.Length;

        var varianceSum = 0.0;
        for (var i = 0; i < individuals.Length; i++)
        {
            var diff = individuals[i].Fitness - AverageFitness;
            varianceSum += diff * diff;
        }

        FitnessStdDev = Math.Sqrt(varianceSum / individuals.Length);
        AveragePairwiseDistance = CalculateAveragePairwiseDistance(individuals);
    }

    /// <summary>
    /// Особи, входящие в кластер.
    /// </summary>
    public IReadOnlyList<Individual> Individuals { get; }

    /// <summary>
    /// Общий размер популяции для вычисления относительной плотности кластера.
    /// </summary>
    public int TotalPopulationSize { get; }

    /// <summary>
    /// Плотность кластера D_BI = N_BI / N_POP.
    /// Показывает долю особей кластера от общей численности популяции.
    /// </summary>
    public double Density { get; }

    /// <summary>
    /// Центр кластера BI_HUB, вычисленный как среднее арифметическое координат позиций особей кластера.
    /// </summary>
    public IReadOnlyList<double> Center { get; }

    /// <summary>
    /// Среднее значение функции приспособленности особей кластера.
    /// </summary>
    public double AverageFitness { get; }

    /// <summary>
    /// Стандартное отклонение функции приспособленности особей в кластере.
    /// </summary>
    public double FitnessStdDev { get; }

    /// <summary>
    /// Лучшая особь в кластере с наименьшей приспособленностью для задачи минимизации.
    /// </summary>
    public Individual BestIndividual { get; }

    /// <summary>
    /// Худшая особь в кластере с наибольшей приспособленностью для задачи минимизации.
    /// </summary>
    public Individual WorstIndividual { get; }

    /// <summary>
    /// Средняя попарная евклидова дистанция между особями кластера.
    /// </summary>
    public double AveragePairwiseDistance { get; }

    private static double[] CalculateCenter(IReadOnlyList<Individual> individuals)
    {
        var dimensions = individuals[0].Position.Count;
        var center = new double[dimensions];

        for (var i = 0; i < individuals.Count; i++)
        {
            var position = individuals[i].Position;
            for (var d = 0; d < dimensions; d++)
                center[d] += position[d];
        }

        for (var d = 0; d < dimensions; d++)
            center[d] /= individuals.Count;

        return center;
    }

    private static double CalculateAveragePairwiseDistance(IReadOnlyList<Individual> individuals)
    {
        var count = individuals.Count;
        if (count <= 1)
            return 0.0;

        var sumDistance = 0.0;

        for (var i = 0; i < count - 1; i++)
        {
            var posI = individuals[i].Position;
            for (var j = i + 1; j < count; j++)
            {
                var posJ = individuals[j].Position;
                var distSq = 0.0;
                for (var d = 0; d < posI.Count; d++)
                {
                    var diff = posI[d] - posJ[d];
                    distSq += diff * diff;
                }

                sumDistance += Math.Sqrt(distSq);
            }
        }

        return (2.0 * sumDistance) / ((double)count * (count - 1));
    }
}
