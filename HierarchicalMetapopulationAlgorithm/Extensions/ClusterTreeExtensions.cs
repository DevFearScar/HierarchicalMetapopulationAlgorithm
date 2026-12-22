namespace Hma;

public static class ClusterTreeExtensions
{
    /// <summary>
    /// Преобразует текущий узел дерева в неизменяемый доменный объект <see cref="Cluster"/>.
    /// </summary>
    public static Cluster ToCluster(this ClusterTree tree) => new(tree.Individuals.ToArray(), tree.TotalPopulationSize);
}