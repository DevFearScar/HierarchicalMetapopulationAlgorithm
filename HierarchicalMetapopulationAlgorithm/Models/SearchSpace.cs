namespace Hma;

/// <summary>
/// Неизменяемое пространство поиска решений оптимизационной задачи.
/// </summary>
public sealed record SearchSpace
{
    /// <summary>
    /// Создание пространства поиска с одинаковыми границами для всех измерений.
    /// </summary>
    /// <param name="dimensions">Размерность задачи.</param>
    /// <param name="lowerBound">Нижняя граница значений переменных.</param>
    /// <param name="upperBound">Верхняя граница значений переменных.</param>
    public SearchSpace(int dimensions, double lowerBound, double upperBound)
    {
        if (dimensions <= 0)
            throw new ArgumentOutOfRangeException(nameof(dimensions), "Размерность должна быть больше нуля.");

        if (lowerBound >= upperBound)
            throw new ArgumentException("Нижняя граница должна быть строго меньше верхней границы.");

        Dimensions = dimensions;
        LowerBound = lowerBound;
        UpperBound = upperBound;

        var bounds = new DimensionBound[dimensions];
        for (var i = 0; i < dimensions; i++)
        {
            bounds[i] = new DimensionBound(lowerBound, upperBound);
        }

        Bounds = bounds;
    }

    /// <summary>
    /// Создание пространства поиска с индивидуальными границами для каждого измерения.
    /// </summary>
    /// <param name="bounds">Массив границ измерений.</param>
    public SearchSpace(DimensionBound[] bounds)
    {
        ArgumentNullException.ThrowIfNull(bounds);
        if (bounds.Length == 0)
            throw new ArgumentException("Пространство поиска должно содержать хотя бы одно измерение.", nameof(bounds));

        Bounds = bounds;
        Dimensions = bounds.Length;
        LowerBound = bounds.Min(b => b.Min);
        UpperBound = bounds.Max(b => b.Max);
    }

    /// <summary>
    /// Размерность задачи (число переменных целевой функции).
    /// </summary>
    public int Dimensions { get; }

    /// <summary>
    /// Минимальная нижняя граница пространства решений.
    /// </summary>
    public double LowerBound { get; }

    /// <summary>
    /// Максимальная верхняя граница пространства решений.
    /// </summary>
    public double UpperBound { get; }

    /// <summary>
    /// Границы для каждого отдельного измерения пространства поиска.
    /// </summary>
    public IReadOnlyList<DimensionBound> Bounds { get; }

    /// <summary>
    /// Генерация случайной позиции внутри пространства поиска с использованием равномерного распределения.
    /// </summary>
    public double[] GenerateRandomPosition() => GenerateRandomPosition(Random.Shared);

    /// <summary>
    /// Генерация случайной позиции внутри пространства поиска с использованием указанного генератора случайных чисел.
    /// </summary>
    /// <param name="random">Генератор случайных чисел.</param>
    public double[] GenerateRandomPosition(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        var position = new double[Dimensions];

        for (var i = 0; i < Dimensions; i++)
        {
            var bound = Bounds[i];
            position[i] = bound.Min + random.NextDouble() * (bound.Max - bound.Min);
        }

        return position;
    }

    /// <summary>
    /// Ограничение вектора позиции границами пространства поиска.
    /// </summary>
    /// <param name="position">Вектор координат решения.</param>
    /// <returns>Новый массив координат, ограниченный границами пространства поиска.</returns>
    /// <exception cref="ArgumentNullException">Выбрасывается, если position равен null.</exception>
    /// <exception cref="ArgumentException">Выбрасывается, если размерность вектора не совпадает с размерностью пространства поиска.</exception>
    public double[] Clamp(IReadOnlyList<double> position)
    {
        ArgumentNullException.ThrowIfNull(position);

        if (position.Count != Dimensions)
            throw new ArgumentException($"Размерность вектора позиции ({position.Count}) не соответствует размерности пространства поиска ({Dimensions}).", nameof(position));

        var clamped = new double[Dimensions];

        for (var i = 0; i < Dimensions; i++)
        {
            clamped[i] = Bounds[i].Clamp(position[i]);
        }

        return clamped;
    }
}