namespace Hma;

/// <summary>
/// Методы расширения для анализа и геометрических операций над кластерами в евклидовом пространстве.
/// </summary>
public static class ClusterExtensions
{
    /// <summary>
    /// Слияние двух кластеров с возвратом нового кластера.
    /// </summary>
    /// <param name="source">Первый кластер.</param>
    /// <param name="other">Второй кластер.</param>
    /// <returns>Объединенный кластер.</returns>
    public static Cluster Merge(this Cluster source, Cluster other)
    {
        var combined = new Individual[source.Individuals.Count + other.Individuals.Count];
        for (var i = 0; i < source.Individuals.Count; i++)
        {
            combined[i] = source.Individuals[i];
        }

        for (var i = 0; i < other.Individuals.Count; i++)
        {
            combined[source.Individuals.Count + i] = other.Individuals[i];
        }

        return new Cluster(combined, source.TotalPopulationSize);
    }

    /// <summary>
    /// Поиск ближайшего кластера из коллекции кандидатов по евклидову расстоянию между их центрами.
    /// </summary>
    /// <param name="source">Исходный кластер.</param>
    /// <param name="candidates">Набор кластеров-кандидатов.</param>
    /// <param name="nearest">Найденный ближайший кластер при успешном поиске.</param>
    /// <returns>True, если подходящий ближайший кластер найден, иначе false.</returns>
    public static bool TryFindNearestCluster(this Cluster source, IReadOnlyList<Cluster> candidates, out Cluster nearest)
    {
        var minDistance = double.MaxValue;
        Cluster? found = null;

        for (var i = 0; i < candidates.Count; i++)
        {
            var candidate = candidates[i];
            if (ReferenceEquals(candidate, source))
                continue;

            var distance = StochasticsUtility.CalculateDistance(source.Center, candidate.Center);
            if (distance < minDistance)
            {
                minDistance = distance;
                found = candidate;
            }
        }

        if (found != null)
        {
            nearest = found;
            return true;
        }

        nearest = source;
        return false;
    }

    /// <summary>
    /// Расчет совокупного стандартного отклонения функции приспособленности для объединенного набора всех особей из кластеров.
    /// </summary>
    /// <param name="clusters">Коллекция кластеров.</param>
    /// <returns>Значение стандартного отклонения фитнеса.</returns>
    public static double CalculateTotalFitnessStdDev(this IReadOnlyList<Cluster> clusters)
    {
        var totalCount = clusters.Sum(t => t.Individuals.Count);

        if (totalCount == 0) 
            return 0.0;

        var sum = 0.0;
        for (var i = 0; i < clusters.Count; i++)
        {
            var individuals = clusters[i].Individuals;
            for (var j = 0; j < individuals.Count; j++)
            {
                sum += individuals[j].Fitness;
            }
        }

        var mean = sum / totalCount;
        var varianceSum = 0.0;
        for (var i = 0; i < clusters.Count; i++)
        {
            var individuals = clusters[i].Individuals;
            for (var j = 0; j < individuals.Count; j++)
            {
                var diff = individuals[j].Fitness - mean;
                varianceSum += diff * diff;
            }
        }

        return Math.Sqrt(varianceSum / totalCount);
    }

    /// <summary>
    /// Расчет средней приспособленности особей по всей совокупности кластеров.
    /// </summary>
    /// <param name="clusters">Коллекция кластеров.</param>
    /// <returns>Среднее значение фитнеса.</returns>
    public static double CalculateAverageFitness(this IReadOnlyList<Cluster> clusters)
    {
        var totalCount = 0;
        var sum = 0.0;

        for (var i = 0; i < clusters.Count; i++)
        {
            var individuals = clusters[i].Individuals;
            for (var j = 0; j < individuals.Count; j++)
            {
                sum += individuals[j].Fitness;
                totalCount++;
            }
        }

        return totalCount == 0 ? 0.0 : sum / totalCount;
    }

    /// <summary>
    /// Расчет средней плотности кластеров в коллекции.
    /// </summary>
    /// <param name="clusters">Коллекция кластеров.</param>
    /// <returns>Средняя плотность кластеров.</returns>
    public static double CalculateAverageDensity(this IReadOnlyList<Cluster> clusters)
    {
        if (clusters.Count == 0)
            return 0.0;

        var sum = 0.0;
        for (var i = 0; i < clusters.Count; i++)
        {
            sum += clusters[i].Density;
        }

        return sum / clusters.Count;
    }
}
