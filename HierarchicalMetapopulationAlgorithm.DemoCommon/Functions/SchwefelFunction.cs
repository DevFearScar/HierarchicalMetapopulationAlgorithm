namespace Hma.DemoCommon;

/// <summary>
/// Функция Швефеля (Schwefel 2.26):
/// f(x) = 418.9828872724338 * d - sum(x_i * sin(sqrt(|x_i|))), x_i in [-500, 500].
/// Глобальный минимум: x_i* = 420.968746, f(x*) = 0.
/// </summary>
public sealed class SchwefelFunction(double lowerBound = -500.0, double upperBound = 500.0) : IFitnessFunction
{
    private const double SchwefelConstant = 418.9828872724338;
    private long _functionEvaluations;

    /// <inheritdoc />
    public string Name => "Швефель (Schwefel)";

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
            sum += xi * Math.Sin(Math.Sqrt(Math.Abs(xi)));
        }

        var result = SchwefelConstant * n - sum;
        return Math.Max(0.0, result);
    }
}
