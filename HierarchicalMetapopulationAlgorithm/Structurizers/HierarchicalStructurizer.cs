namespace Hma;

/// <summary>
/// Компонент построения иерархической структуры субпопуляций на основе агломеративной кластеризации (снизу-вверх).
/// Реализует поиск плотных независимых ядер (Bi_hub) и их восходящее расширение с ограничением
/// по порогу различия (Dissimilarity) и запретом слияния с другими ядрами.
/// </summary>
internal sealed class HierarchicalStructurizer(Settings settings, IHierarchicalClusterer clusterer)
{
    private readonly IHierarchicalClusterer _clusterer = clusterer ?? throw new ArgumentNullException(nameof(clusterer));

    private readonly Settings _settings = settings ?? throw new ArgumentNullException(nameof(settings));

    /// <summary>
    /// Построение иерархической структуры субпопуляций (кластеров) для текущей популяции особей.
    /// </summary>
    /// <param name="population">Текущая популяция особей.</param>
    /// <returns>Результат построения иерархической структуры (дерево и непересекающиеся кластеры).</returns>
    public HierarchicalStructurizerResult Build(Population population)
    {
        ArgumentNullException.ThrowIfNull(population);

        var clusterTree = _clusterer.Clusterize(population);
        if (clusterTree.Count == 0)
            return new HierarchicalStructurizerResult
            {
                Tree = clusterTree,
                Clusters = []
            };

        var biHubs = SelectBiHubs(clusterTree);
        var clusters = ExpandHubs(biHubs, clusterTree, population.Count);

        return new HierarchicalStructurizerResult
        {
            Tree = clusterTree,
            Clusters = clusters
        };
    }

    /// <summary>
    /// Этап 1: Поиск и маркировка независимых хабов (Bi_hub) снизу вверх (Post-Order) по дереву кластеров.
    /// Узел выбирается хабом, если его плотность D >= ClusterDensityThreshold и он не пересекается
    /// с особями ранее отобранных хабов.
    /// </summary>
    private List<ClusterTree> SelectBiHubs(ClusterTree clusterTree)
    {
        var biHubs = new List<ClusterTree>();
        var markedIndividuals = new HashSet<Individual>(ReferenceEqualityComparer.Instance);
        var hubThreshold = _settings.ClusterDensityThreshold;

        foreach (var node in clusterTree.TraversePostOrder())
        {
            if (node.Density < hubThreshold)
                continue;

            if (node.Individuals.Any(markedIndividuals.Contains))
                continue;

            foreach (var ind in node.Individuals)
                markedIndividuals.Add(ind);

            biHubs.Add(node);
        }

        if (biHubs.Count != 0)
            return biHubs;

        if (clusterTree.Children.Count > 0)
            biHubs.AddRange(clusterTree.Children);
        else
            biHubs.Add(clusterTree);

        return biHubs;
    }

    /// <summary>
    /// Этап 2: Восходящее расширение отобранных хабов (снизу вверх) к родительским узлам
    /// и распределение свободных особей (донабор) к ближайшим сформированным кластерам.
    /// Подъем прекращается при достижении целевого размера MinClusterSize, при превышении DissimilarityThreshold,
    /// либо если кандидат-родитель содержит в себе особи любого другого уже отмеченного хаба (Вариант 2).
    /// </summary>
    private Cluster[] ExpandHubs(IReadOnlyList<ClusterTree> biHubs, ClusterTree rootTree, int totalPopulation)
    {
        var confirmedHubs = new HashSet<ClusterTree>(ReferenceEqualityComparer.Instance);
        var minSize = _settings.MinClusterSize;
        var dissimilarityThreshold = _settings.DissimilarityThreshold;

        foreach (var hub in biHubs)
        {
            var otherHubIndividuals = new HashSet<Individual>(
                biHubs.Where(h => !ReferenceEquals(h, hub)).SelectMany(h => h.Individuals),
                ReferenceEqualityComparer.Instance);

            var current = hub;

            while (current.Count < minSize && current.Parent != null)
            {
                var candidateParent = current.Parent;
                if (candidateParent.Dissimilarity > dissimilarityThreshold)
                    break;

                if (candidateParent.Individuals.Any(otherHubIndividuals.Contains))
                    break;

                current = candidateParent;
            }

            confirmedHubs.Add(current);
        }

        var clusterMembers = confirmedHubs
            .Select(h => new HashSet<Individual>(h.Individuals, ReferenceEqualityComparer.Instance))
            .ToList();

        var coveredIndividuals = new HashSet<Individual>(
            clusterMembers.SelectMany(m => m),
            ReferenceEqualityComparer.Instance);

        var unassignedIndividuals = rootTree.Individuals
            .Where(ind => !coveredIndividuals.Contains(ind))
            .ToList();

        if (clusterMembers.Count == 0)
            return [new Cluster(rootTree.Individuals.ToArray(), totalPopulation)];

        if (unassignedIndividuals.Count == 0)
            return clusterMembers
                .Where(m => m.Count > 0)
                .Select(m => new Cluster(m.ToArray(), totalPopulation))
                .ToArray();

        var centers = clusterMembers
            .Select(m => CalculateCenter(m.ToList()))
            .ToList();

        foreach (var unassigned in unassignedIndividuals)
        {
            var bestClusterIdx = 0;
            var minDistance = double.MaxValue;

            for (var c = 0; c < centers.Count; c++)
            {
                var distance = StochasticsUtility.CalculateDistance(unassigned.Position, centers[c]);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    bestClusterIdx = c;
                }
            }

            clusterMembers[bestClusterIdx].Add(unassigned);
        }

        return clusterMembers
            .Where(m => m.Count > 0)
            .Select(m => new Cluster(m.ToArray(), totalPopulation))
            .ToArray();
    }

    /// <summary>
    /// Вычисление геометрического центра множества особей.
    /// </summary>
    private static double[] CalculateCenter(IReadOnlyList<Individual> individuals)
    {
        if (individuals.Count == 0)
            return [];

        var dimensions = individuals[0].Position.Count;
        var center = new double[dimensions];

        for (var i = 0; i < individuals.Count; i++)
        {
            var position = individuals[i].Position;
            for (var d = 0; d < dimensions; d++)
                center[d] += position[d];
        }

        for (var d = 0; d < dimensions; d++)
            center[d] /= individuals.Count;

        return center;
    }
}