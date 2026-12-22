using Hma;

namespace Hma.Maths;

/// <summary>
/// Кластеризатор, реализующий быстрое построение иерархического дерева кластеров (дендрограммы)
/// по методу средней связи (UPGMA / Average Linkage) на основе формулы Ланса-Вильямса и евклидовой метрики.
/// </summary>
public sealed class AglomeraClusterer : IHierarchicalClusterer
{
    /// <inheritdoc />
    public ClusterTree Clusterize(Population population)
    {
        ArgumentNullException.ThrowIfNull(population);

        var n = population.Count;
        if (n == 0)
            return new ClusterTree([], 0);
        if (n == 1)
            return new ClusterTree([population[0]], 1);

        var individuals = population.Individuals;
        var totalPopulation = n;

        var maxNodes = 2 * n - 1;
        var nodes = new ClusterTree[maxNodes];
        var clusterSizes = new int[maxNodes];
        var activeClusters = new List<int>(n);

        for (var i = 0; i < n; i++)
        {
            nodes[i] = new ClusterTree([individuals[i]], totalPopulation, 0.0);
            clusterSizes[i] = 1;
            activeClusters.Add(i);
        }

        var dist = new double[maxNodes, maxNodes];

        for (var i = 0; i < n; i++)
        {
            var posI = individuals[i].Position;
            for (var j = i + 1; j < n; j++)
            {
                var d = StochasticsUtility.CalculateDistance(posI, individuals[j].Position);
                dist[i, j] = d;
                dist[j, i] = d;
            }
        }

        var nextId = n;
        while (activeClusters.Count > 1)
        {
            var bestDist = double.MaxValue;
            var bestI = -1;
            var bestJ = -1;
            var bestIdxA = -1;
            var bestIdxB = -1;

            var activeCount = activeClusters.Count;
            for (var a = 0; a < activeCount; a++)
            {
                var i = activeClusters[a];
                for (var b = a + 1; b < activeCount; b++)
                {
                    var j = activeClusters[b];
                    var d = dist[i, j];
                    if (d < bestDist)
                    {
                        bestDist = d;
                        bestI = i;
                        bestJ = j;
                        bestIdxA = a;
                        bestIdxB = b;
                    }
                }
            }

            var nodeA = nodes[bestI];
            var nodeB = nodes[bestJ];
            var sizeA = clusterSizes[bestI];
            var sizeB = clusterSizes[bestJ];
            var mergedSize = sizeA + sizeB;

            var mergedInds = new Individual[mergedSize];
            var indsA = nodeA.Individuals;
            var indsB = nodeB.Individuals;
            for (var k = 0; k < sizeA; k++)
                mergedInds[k] = indsA[k];
            for (var k = 0; k < sizeB; k++)
                mergedInds[sizeA + k] = indsB[k];

            var mergedNode = new ClusterTree(
                mergedInds,
                totalPopulation,
                bestDist,
                [nodeA, nodeB]);

            nodes[nextId] = mergedNode;
            clusterSizes[nextId] = mergedSize;

            for (var a = 0; a < activeCount; a++)
            {
                var k = activeClusters[a];
                if (k == bestI || k == bestJ)
                    continue;

                var dAk = dist[bestI, k];
                var dBk = dist[bestJ, k];
                var dMergedK = (sizeA * dAk + sizeB * dBk) / mergedSize;

                dist[nextId, k] = dMergedK;
                dist[k, nextId] = dMergedK;
            }

            if (bestIdxA > bestIdxB)
            {
                activeClusters.RemoveAt(bestIdxA);
                activeClusters.RemoveAt(bestIdxB);
            }
            else
            {
                activeClusters.RemoveAt(bestIdxB);
                activeClusters.RemoveAt(bestIdxA);
            }

            activeClusters.Add(nextId);
            nextId++;
        }

        return nodes[nextId - 1];
    }
}
