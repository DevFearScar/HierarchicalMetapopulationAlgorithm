namespace Hma;

/// <summary>
/// Границы диапазона поиска для отдельного измерения.
/// </summary>
/// <param name="Min">Нижняя граница диапазона.</param>
/// <param name="Max">Верхняя граница диапазона.</param>
public record DimensionBound(double Min, double Max)
{
    /// <summary>
    /// Проверка и ограничение значения границами диапазона.
    /// </summary>
    public double Clamp(double value) => Math.Clamp(value, Min, Max);
}
