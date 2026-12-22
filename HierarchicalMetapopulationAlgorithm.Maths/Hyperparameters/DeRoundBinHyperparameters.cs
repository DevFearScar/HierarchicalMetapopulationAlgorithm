using Hma;

namespace Hma.Maths;

/// <summary>
/// Гиперпараметры алгоритма дифференциальной эволюции (DE/rand/1/bin).
/// </summary>
public sealed record DeRoundBinHyperparameters(SearchSpace SearchSpace, double F = 0.8, double CR = 0.9);
