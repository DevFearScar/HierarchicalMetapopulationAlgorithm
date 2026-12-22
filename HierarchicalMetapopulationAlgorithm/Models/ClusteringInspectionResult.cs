namespace Hma;

/// <summary>
/// Результат пробной кластеризации популяции для подбора и инспекции порога Dissimilarity.
/// Предоставляет информацию о сформированных кластерах, распределении особей и свободных особях.
/// </summary>
public sealed record ClusteringInspectionResult(
    IReadOnlyList<Cluster> Clusters,
    Population Population,
    ClusterTree? Tree,
    double DissimilarityThreshold)
{
    /// <summary>
    /// Общее количество особей в популяции.
    /// </summary>
    public int TotalCount => Population.Count;

    /// <summary>
    /// Количество уникальных особей, вошедших в сформированные кластеры.
    /// </summary>
    public int ClusteredCount => Clusters
        .SelectMany(c => c.Individuals)
        .Distinct(ReferenceEqualityComparer.Instance)
        .Count();

    /// <summary>
    /// Количество свободных особей, оставшихся вне сформированных кластеров.
    /// </summary>
    public int FreeCount => Math.Max(0, TotalCount - ClusteredCount);

    /// <summary>
    /// Доля особей, вошедших в кластеры.
    /// </summary>
    public double ClusteredRatio => TotalCount > 0 ? (double)ClusteredCount / TotalCount : 0.0;

    /// <summary>
    /// Доля свободных особей от общего размера популяции.
    /// </summary>
    public double FreeRatio => TotalCount > 0 ? (double)FreeCount / TotalCount : 0.0;

    public override string ToString() =>
        $"Порог Dissimilarity: {DissimilarityThreshold:F4} | Кластеров: {Clusters.Count} | " +
        $"В кластерах: {ClusteredCount}/{TotalCount} ({ClusteredRatio:P1}) | Свободных: {FreeCount} ({FreeRatio:P1})";
}
