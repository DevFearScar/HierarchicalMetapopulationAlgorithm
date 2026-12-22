namespace Hma.DemoCommon;

/// <summary>
/// Функция Гриванка (Griewank):
/// f(x) = (1 / 4000) * sum(x_i^2) - prod(cos(x_i / sqrt(i))) + 1, x_i in [-600, 600].
/// Глобальный минимум: f(0, ..., 0) = 0.
/// </summary>
public sealed class GriewankFunction(double lowerBound = -600.0, double upperBound = 600.0) : IFitnessFunction
{
    private long _functionEvaluations;

    /// <inheritdoc />
    public string Name => "Гриванк (Griewank)";

    /// <summary>
    /// Нижняя граница области поиска.
    /// </summary>
    public double LowerBound { get; } = lowerBound;

    /// <summary>
    /// Верхняя граница области поиска.
    /// </summary>
    public double UpperBound { get; } = upperBound;

    /// <inheritdoc />
    public long FunctionEvaluations => Interlocked.Read(ref _functionEvaluations);

    /// <inheritdoc />
    public double Evaluate(IReadOnlyList<double> position)
    {
        ArgumentNullException.ThrowIfNull(position);

        Interlocked.Increment(ref _functionEvaluations);

        var n = position.Count;
        if (n == 0)
            return 0.0;

        var sum = 0.0;
        var prod = 1.0;

        for (var i = 0; i < n; i++)
        {
            var xi = position[i];
            sum += xi * xi;
            prod *= Math.Cos(xi / Math.Sqrt(i + 1));
        }

        var result = (sum / 4000.0) - prod + 1.0;
        return Math.Max(0.0, result);
    }
}
