namespace Hma;

/// <summary>
/// Неизменяемая популяция особей.
/// Все статистические характеристики рассчитываются один раз при создании экземпляра.
/// Все модифицирующие операции возвращают новый экземпляр популяции.
/// </summary>
public sealed record Population
{
    /// <summary>
    /// Создание популяции на основе массива особей с предварительным расчетом статистик.
    /// </summary>
    /// <param name="individuals">Массив особей популяции.</param>
    public Population(Individual[] individuals)
    {
        ArgumentNullException.ThrowIfNull(individuals);
        if (individuals.Length == 0)
            throw new ArgumentException("Популяция не может быть пустой.", nameof(individuals));

        Individuals = individuals;
        Count = individuals.Length;

        var best = individuals[0];
        var worst = individuals[0];
        var sum = 0.0;

        for (var i = 0; i < Count; i++)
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
        AverageFitness = sum / Count;

        var varianceSum = 0.0;
        for (var i = 0; i < Count; i++)
        {
            var diff = individuals[i].Fitness - AverageFitness;
            varianceSum += diff * diff;
        }

        FitnessStdDev = Math.Sqrt(varianceSum / Count);
    }

    /// <summary>
    /// Список особей популяции.
    /// </summary>
    public IReadOnlyList<Individual> Individuals { get; }

    /// <summary>
    /// Количество особей в популяции.
    /// </summary>
    public int Count { get; }

    /// <summary>
    /// Лучшая особь в популяции с минимальным значением фитнеса для задачи минимизации.
    /// </summary>
    public Individual BestIndividual { get; }

    /// <summary>
    /// Худшая особь в популяции с максимальным значением фитнеса для задачи минимизации.
    /// </summary>
    public Individual WorstIndividual { get; }

    /// <summary>
    /// Средняя приспособленность особей популяции.
    /// </summary>
    public double AverageFitness { get; }

    /// <summary>
    /// Стандартное отклонение приспособленности в популяции.
    /// </summary>
    public double FitnessStdDev { get; }

    /// <summary>
    /// Доступ к особи по индексу.
    /// </summary>
    public Individual this[int index] => Individuals[index];

    /// <summary>
    /// Добавление особи с возвратом новой популяции.
    /// </summary>
    public Population Add(Individual individual)
    {
        ArgumentNullException.ThrowIfNull(individual);
        var next = new Individual[Count + 1];
        for (var i = 0; i < Count; i++)
        {
            next[i] = Individuals[i];
        }

        next[Count] = individual;
        return new Population(next);
    }

    /// <summary>
    /// Добавление набора особей с возвратом новой популяции.
    /// </summary>
    public Population AddRange(IReadOnlyList<Individual> individuals)
    {
        ArgumentNullException.ThrowIfNull(individuals);
        var next = new Individual[Count + individuals.Count];
        for (var i = 0; i < Count; i++)
        {
            next[i] = Individuals[i];
        }

        for (var i = 0; i < individuals.Count; i++)
        {
            next[Count + i] = individuals[i];
        }

        return new Population(next);
    }

    /// <summary>
    /// Замена особи по указанному индексу с возвратом новой популяции.
    /// </summary>
    public Population Replace(int index, Individual individual)
    {
        ArgumentNullException.ThrowIfNull(individual);
        var next = Individuals.ToArray();
        next[index] = individual;
        return new Population(next);
    }

    /// <summary>
    /// Сортировка особей популяции по возрастанию приспособленности для задачи минимизации.
    /// </summary>
    public Population SortByFitness() => new(Individuals.OrderBy(ind => ind.Fitness).ToArray());
}
