namespace Hma;

/// <summary>
/// Реализация фитнес-функции на основе делегата с потокобезопасным подсчетом обращений.
/// </summary>
internal sealed class DelegateFitnessFunction(string name, Func<IReadOnlyList<double>, double> evaluator) : IFitnessFunction
{
    private long _functionEvaluations;

    /// <inheritdoc />
    public string Name { get; } = name ?? throw new ArgumentNullException(nameof(name));

    /// <inheritdoc />
    public long FunctionEvaluations => Interlocked.Read(ref _functionEvaluations);

    /// <inheritdoc />
    public double Evaluate(IReadOnlyList<double> position)
    {
        Interlocked.Increment(ref _functionEvaluations);
        return evaluator(position);
    }
}
