namespace Hma;

/// <summary>
/// Результат этапа агломеративной иерархической структуризации субпопуляций.
/// </summary>
public sealed class HierarchicalStructurizerResult : IProcessResult
{
    /// <summary>
    /// Номер глобального цикла алгоритма.
    /// </summary>
    public int Cycle { get; set; }

    /// <summary>
    /// Построенное дерево кластеров (дендрограмма).
    /// </summary>
    public required ClusterTree Tree { get; init; }

    /// <summary>
    /// Сформированные непересекающиеся кластеры.
    /// </summary>
    public required IReadOnlyList<Cluster> Clusters { get; init; }
}
