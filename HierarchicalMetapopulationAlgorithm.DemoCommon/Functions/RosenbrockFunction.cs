namespace Hma.DemoCommon;

/// <summary>
/// Функция Розенброка (Rosenbrock / Valley / Banana):
/// f(x) = sum_{i=1}^{d-1} [100 * (x_{i+1} - x_i^2)^2 + (x_i - 1)^2], x_i in [-30, 30].
/// Глобальный минимум: f(1, ..., 1) = 0.
/// </summary>
public sealed class RosenbrockFunction(double lowerBound = -30.0, double upperBound = 30.0) : IFitnessFunction
{
    private long _functionEvaluations;

    /// <inheritdoc />
    public string Name => "Розенброк (Rosenbrock)";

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
        if (n <= 1)
            return 0.0;

        var sum = 0.0;
        for (var i = 0; i < n - 1; i++)
        {
            var xi = position[i];
            var next = position[i + 1];
            var term1 = next - xi * xi;
            var term2 = xi - 1.0;
            sum += 100.0 * term1 * term1 + term2 * term2;
        }

        return Math.Max(0.0, sum);
    }
}
