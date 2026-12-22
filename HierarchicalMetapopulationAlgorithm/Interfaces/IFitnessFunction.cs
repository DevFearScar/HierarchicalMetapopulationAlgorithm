namespace Hma;

/// <summary>
/// Целевая фитнес-функция для вычисления критерия оптимизации.
/// </summary>
public interface IFitnessFunction
{
    /// <summary>
    /// Название целевой функции.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Общее количество вычислений целевой функции (Function Evaluations / FE).
    /// </summary>
    long FunctionEvaluations { get; }

    /// <summary>
    /// Вычисление значения целевой функции для заданного вектора переменных.
    /// При каждом вызове внутренний счетчик FunctionEvaluations атомарно увеличивается.
    /// </summary>
    /// <param name="position">Вектор параметров решения.</param>
    /// <returns>Значение целевой функции f(position).</returns>
    double Evaluate(IReadOnlyList<double> position);
}