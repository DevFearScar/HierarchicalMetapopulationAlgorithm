namespace Hma;

/// <summary>
/// Вспомогательный класс для удобного создания экземпляров <see cref="IFitnessFunction"/>.
/// </summary>
public static class FitnessFunctionUtils
{
    /// <summary>
    /// Создание фитнес-функции на основе имени и делегата вычисления.
    /// </summary>
    public static IFitnessFunction Create(string name, Func<IReadOnlyList<double>, double> evaluator) =>
        new DelegateFitnessFunction(name, evaluator);
}
