namespace Hma.DemoCommon;

/// <summary>
/// Функция Квинга (Qing):
/// f(x) = sum((x_i^2 - i)^2), x_i in [-500, 500], i = 1, ..., d.
/// Глобальные минимумы: x_i* = +-sqrt(i), f(x*) = 0.
/// </summary>
public sealed class QingFunction(double lowerBound = -500.0, double upperBound = 500.0) : IFitnessFunction
{
    private long _functionEvaluations;

    /// <inheritdoc />
    public string Name => "Квинг (Qing)";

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
        for (var i = 0; i < n; i++)
        {
            var xi = position[i];
            var diff = xi * xi - (i + 1);
            sum += diff * diff;
        }

        return Math.Max(0.0, sum);
    }
}
