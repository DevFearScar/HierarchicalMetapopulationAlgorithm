namespace Hma;

/// <summary>
/// Иерархическое дерево кластеров (дендрограмма), отражающее последовательное объединение особей в пространстве решений.
/// Каждый узел дерева представляет собой кластер особей, ссылается на дочерние подкластеры (детей)
/// и на родительский узел (для возможности восходящего обхода / "подъема").
/// </summary>
public sealed class ClusterTree
{
    private readonly List<ClusterTree> _children = [];

    /// <summary>
    /// Инициализация узла дерева кластеров.
    /// </summary>
    /// <param name="individuals">Особи, входящие в данный узел (поддерево).</param>
    /// <param name="totalPopulationSize">Общий размер популяции для вычисления плотности.</param>
    /// <param name="dissimilarity">Уровень различия (дистанция слияния в дендрограмме).</param>
    /// <param name="children">Дочерние подкластеры (null для листьев).</param>
    public ClusterTree(
        IReadOnlyList<Individual> individuals,
        int totalPopulationSize,
        double dissimilarity = 0.0,
        IEnumerable<ClusterTree>? children = null)
    {
        Individuals = individuals ?? throw new ArgumentNullException(nameof(individuals));
        TotalPopulationSize = totalPopulationSize;
        Dissimilarity = dissimilarity;

        if (children == null)
            return;

        foreach (var child in children)
        {
            child.Parent = this;
            _children.Add(child);
        }
    }

    /// <summary>
    /// Особи, входящие в данный узел (поддерево).
    /// </summary>
    public IReadOnlyList<Individual> Individuals { get; }

    /// <summary>
    /// Дочерние подкластеры (ветви слияния в дендрограмме).
    /// </summary>
    public IReadOnlyList<ClusterTree> Children => _children;

    /// <summary>
    /// Родительский кластер в иерархии (null для корневого узла).
    /// </summary>
    public ClusterTree? Parent { get; private set; }

    /// <summary>
    /// Уровень различия (дистанция слияния) в дендрограмме.
    /// </summary>
    public double Dissimilarity { get; }

    /// <summary>
    /// Общий размер популяции для расчета относительной плотности.
    /// </summary>
    public int TotalPopulationSize { get; }

    /// <summary>
    /// Количество особей в данном узле.
    /// </summary>
    public int Count => Individuals.Count;

    /// <summary>
    /// Относительная плотность D_BI = N_BI / N_POP.
    /// </summary>
    public double Density => TotalPopulationSize > 0 ? (double)Count / TotalPopulationSize : 0.0;

    /// <summary>
    /// Является ли данный узел листом дерева (отдельная особь).
    /// </summary>
    public bool IsLeaf => _children.Count == 0;

    /// <summary>
    /// Является ли данный узел корнем дерева.
    /// </summary>
    public bool IsRoot => Parent == null;

    /// <summary>
    /// Обход всех узлов дерева в прямом порядке (Pre-Order: узел -> дети).
    /// </summary>
    public IEnumerable<ClusterTree> TraversePreOrder()
    {
        yield return this;
        foreach (var child in _children)
        {
            foreach (var node in child.TraversePreOrder())
                yield return node;
        }
    }

    /// <summary>
    /// Обход всех узлов дерева в обратном порядке (Post-Order: дети -> узел, снизу вверх).
    /// </summary>
    public IEnumerable<ClusterTree> TraversePostOrder()
    {
        foreach (var child in _children)
        {
            foreach (var node in child.TraversePostOrder())
                yield return node;
        }

        yield return this;
    }
}