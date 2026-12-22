namespace Hma.DemoCommon;

/// <summary>
/// Функция Растригина (Rastrigin):
/// f(x) = 10*d + sum(x_i^2 - 10*cos(2*pi*x_i)), x_i in [-5.12, 5.12].
/// Глобальный минимум: f(0, ..., 0) = 0.
/// </summary>
public sealed class RastriginFunction(double lowerBound = -5.12, double upperBound = 5.12) : IFitnessFunction
{
    private long _functionEvaluations;

    /// <inheritdoc />
    public string Name => "Растригин (Rastrigin)";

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
            sum += xi * xi - 10.0 * Math.Cos(2.0 * Math.PI * xi);
        }

        var result = 10.0 * n + sum;
        return Math.Max(0.0, result);
    }
}
