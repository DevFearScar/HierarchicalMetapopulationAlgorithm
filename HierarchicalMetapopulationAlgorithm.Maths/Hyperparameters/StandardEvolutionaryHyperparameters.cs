using Hma;

namespace Hma.Maths;

/// <summary>
/// Гиперпараметры стандартного эволюционного алгоритма (SEA), описанного в каноническом цикле:
/// турнирный отбор, непрерывное арифметическое скрещивание y = alpha * p1 + (1 - alpha) * p2,
/// векторная нормальная мутация y'_j = y_j + sigma * eps_j и (mu + lambda) элитарная селекция Best_NP(P_t U O_t).
/// </summary>
public sealed record StandardEvolutionaryHyperparameters
{
    /// <summary>
    /// Пространство поиска с границами диапазонов переменных.
    /// </summary>
    public required SearchSpace SearchSpace { get; init; }

    /// <summary>
    /// Размер турнира T для селекции родителей (по умолчанию: 2).
    /// </summary>
    public int TournamentSize { get; init; } = 2;

    /// <summary>
    /// Вероятность скрещивания Pc (по умолчанию: 0.90).
    /// </summary>
    public double Pc { get; init; } = 0.90;

    /// <summary>
    /// Вероятность мутации отдельной координаты Pm (по умолчанию: 1.0 / Dimensions).
    /// </summary>
    public double? Pm { get; init; }

    /// <summary>
    /// Масштаб мутации sigma (по умолчанию: 0.512, то есть 0.05 от размаха пространства Растригина).
    /// </summary>
    public double Sigma { get; init; } = 0.512;
}
