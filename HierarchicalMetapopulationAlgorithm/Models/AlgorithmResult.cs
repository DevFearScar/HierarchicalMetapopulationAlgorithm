namespace Hma;

/// <summary>
/// Неизменяемый результат выполнения алгоритма оптимизации.
/// </summary>
public sealed record AlgorithmResult
{
    /// <summary>
    /// Наилучшее найденное решение задачи оптимизации.
    /// </summary>
    public required Individual Solution { get; init; }

    /// <summary>
    /// История наилучших значений функции приспособленности по поколениям.
    /// </summary>
    public IReadOnlyList<double> FitnessHistory { get; init; } = [];

    /// <summary>
    /// Общее количество выполненных поколений.
    /// </summary>
    public int GenerationCount { get; init; }

    /// <summary>
    /// Время выполнения алгоритма в миллисекундах.
    /// </summary>
    public long ExecutionTime { get; init; }

    /// <summary>
    /// Общее количество вычислений целевой функции (Function Evaluations / FE).
    /// </summary>
    public long FunctionEvaluations { get; init; }

    public override string ToString()
    {
        var coordinates = string.Join(", ", Solution.Position.Select(p => p.ToString("F6")));
        return $"Best Fitness: {Solution.Fitness:F10}\n" +
               $"Best Position: [{coordinates}]\n" +
               $"Generations: {GenerationCount}\n" +
               $"FE: {FunctionEvaluations}\n" +
               $"Time: {ExecutionTime} ms\n";
    }
}