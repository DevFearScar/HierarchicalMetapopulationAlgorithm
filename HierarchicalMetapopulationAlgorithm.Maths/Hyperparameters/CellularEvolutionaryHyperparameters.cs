using Hma;

namespace Hma.Maths;

/// <summary>
/// Гиперпараметры клеточного эволюционного алгоритма (cEA).
/// </summary>
public sealed record CellularEvolutionaryHyperparameters
{
    /// <summary>
    /// Пространство поиска с границами диапазонов переменных.
    /// </summary>
    public required SearchSpace SearchSpace { get; init; }

    /// <summary>
    /// Количество случайных соседей каждого узла в графе структуры популяции (степень узла k).
    /// По умолчанию: 4.
    /// </summary>
    public int K { get; init; } = 4;

    /// <summary>
    /// Размер турнира T для отбора родителей из локальной окрестности узла.
    /// По умолчанию: 2 (бинарный турнир).
    /// </summary>
    public int T { get; init; } = 2;

    /// <summary>
    /// Вероятность скрещивания Pc (Crossover Probability) в диапазоне [0.0, 1.0].
    /// По умолчанию: 0.9.
    /// </summary>
    public double Pc { get; init; } = 0.9;

    /// <summary>
    /// Параметр альфа для вещественного скрещивания BLX-alpha (Blend Crossover).
    /// По умолчанию: 0.5.
    /// </summary>
    public double Alpha { get; init; } = 0.5;

    /// <summary>
    /// Вероятность мутации отдельной координаты Pm (Mutation Probability) в диапазоне [0.0, 1.0].
    /// Если не задана (null), по умолчанию принимается 1.0 / Dimensions.
    /// </summary>
    public double? Pm { get; init; }

    /// <summary>
    /// Коэффициент c для вычисления масштаба нормальной мутации относительно размаха кластера:
    /// sigma_j = c * (max_{i in Cluster} x_{ij} - min_{i in Cluster} x_{ij}).
    /// По умолчанию: 0.05.
    /// </summary>
    public double C { get; init; } = 0.05;

    /// <summary>
    /// Минимальная нижняя граница масштаба нормальной мутации sigma_j для кластера.
    /// Если не задана (null), по умолчанию принимается c * globalSpan (например, 0.512 для Растригина).
    /// </summary>
    public double? MinSigma { get; init; }
}
