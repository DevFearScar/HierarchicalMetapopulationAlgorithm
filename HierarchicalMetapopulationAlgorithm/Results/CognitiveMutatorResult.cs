namespace Hma;

/// <summary>
/// Результат этапа локальной DE-эволюции, категоризации и рассеяния застойных кластеров.
/// </summary>
public sealed class CognitiveMutatorResult : IProcessResult
{
    /// <summary>
    /// Номер глобального цикла алгоритма.
    /// </summary>
    public int Cycle { get; set; }

    /// <summary>
    /// Итоговая сформированная популяция после локальной DE-эволюции и рассеяния застойных особей.
    /// </summary>
    public required Population ResultPopulation { get; init; }

    /// <summary>
    /// Сформированные и эволюционировавшие кластеры текущего цикла.
    /// </summary>
    public IReadOnlyList<Cluster> Clusters { get; init; } = [];

    /// <summary>
    /// Среднее значение функции приспособленности по всем сформированным кластерам.
    /// </summary>
    public double AverageClustersFitness { get; init; }

    /// <summary>
    /// Среднее стандартное отклонение функции приспособленности по всем кластерам.
    /// </summary>
    public double AverageClustersStdDev { get; init; }

    /// <summary>
    /// Средняя плотность по всем сформированным кластерам.
    /// </summary>
    public double AverageClustersDensity { get; init; }

    /// <summary>
    /// Средняя попарная евклидова дистанция по всем сформированным кластерам.
    /// </summary>
    public double AverageClustersPairwiseDistance { get; init; }

    /// <summary>
    /// Категории кластеров, где индекс соответствует индексу кластера в массиве кластеров.
    /// </summary>
    public IReadOnlyList<ClusterCategory> ClusterCategories { get; init; } = [];

    /// <summary>
    /// Список особей застойных кластеров, рассеянных при когнитивной мутации.
    /// </summary>
    public List<ScatteredIndividualInfo> ScatteredIndividuals { get; init; } = [];
}
