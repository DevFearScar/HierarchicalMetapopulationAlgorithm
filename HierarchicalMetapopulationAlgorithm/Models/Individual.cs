namespace Hma;

/// <summary>
/// Особь алгоритма оптимизации, представляющая неизменяемый набор параметров решения и значение целевой функции.
/// Для задачи минимизации наилучшим решением считается особь с наименьшим значением приспособленности.
/// </summary>
/// <param name="position">Массив координат решения.</param>
/// <param name="fitness">Значение целевой функции.</param>
public sealed record Individual(double[] position, double fitness) : IComparable<Individual>
{
    /// <summary>
    /// Вектор параметров решения X.
    /// </summary>
    public IReadOnlyList<double> Position { get; } = position ?? throw new ArgumentNullException(nameof(position));

    /// <summary>
    /// Значение целевой функции f(X).
    /// </summary>
    public double Fitness { get; } = fitness;

    /// <summary>
    /// Сравнивает текущую особь с другой по значению целевой функции, затем по координатам.
    /// </summary>
    /// <param name="other">Другая особь для сравнения.</param>
    /// <returns>Результат сравнения особей.</returns>
    public int CompareTo(Individual? other)
    {
        if (ReferenceEquals(this, other))
            return 0;

        if (other is null)
            return 1;

        var fitnessComparison = Fitness.CompareTo(other.Fitness);
        if (fitnessComparison != 0)
            return fitnessComparison;

        var countComparison = Position.Count.CompareTo(other.Position.Count);
        if (countComparison != 0)
            return countComparison;

        for (var i = 0; i < Position.Count; i++)
        {
            var coordComparison = Position[i].CompareTo(other.Position[i]);
            if (coordComparison != 0)
                return coordComparison;
        }

        return 0;
    }

    /// <summary>
    /// Проверяет равенство двух особей по значению целевой функции и координатам (на основе CompareTo).
    /// </summary>
    public bool Equals(Individual? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null)
            return false;

        return CompareTo(other) == 0;
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Fitness);
        for (var i = 0; i < Position.Count; i++)
            hash.Add(Position[i]);

        return hash.ToHashCode();
    }

    /// <inheritdoc />
    public override string ToString()
    {
        var coordinates = string.Join(", ", Position.Select(coordinate => coordinate.ToString("F3")));
        return $"Fitness: {Fitness:F6}, Position: [{coordinates}]";
    }
}
