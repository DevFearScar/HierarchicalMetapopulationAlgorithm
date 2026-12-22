namespace Hma;

/// <summary>
/// Интерфейс эволюционного алгоритма оптимизации особей внутри кластера (субпопуляции).
/// </summary>
public interface IEvolutionaryAlgorithm
{
    /// <summary>
    /// Эволюционирование особей заданного кластера (субпопуляции) на протяжении нескольких поколений.
    /// </summary>
    /// <param name="individuals">Список особей субпопуляции для эволюции.</param>
    /// <param name="generationCount">Количество поколений локальной эволюции.</param>
    /// <param name="evaluateFitness">Делегат вычисления значения функции приспособленности для вектора координат.</param>
    /// <returns>Новый мутированный массив особей после завершения эволюционных поколений.</returns>
    Individual[] Evolve(IReadOnlyList<Individual> individuals, int generationCount, Func<IReadOnlyList<double>, double> evaluateFitness);
}
