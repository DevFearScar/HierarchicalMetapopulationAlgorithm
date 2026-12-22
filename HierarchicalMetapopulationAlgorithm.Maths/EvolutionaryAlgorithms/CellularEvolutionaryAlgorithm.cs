using Hma;

namespace Hma.Maths;

/// <summary>
/// Канонический клеточный эволюционный алгоритм (Cellular Genetic Algorithm, cGA) на структуре графа популяции
/// (согласно теории эволюционной динамики на комплексных структурах, Nature Communications 2024).
/// Для каждой клетки популяции турнирным отбором из её окрестности определяются два родителя,
/// к которым применяется непрерывное арифметическое скрещивание и векторная нормальная мутация.
/// </summary>
public sealed class CellularEvolutionaryAlgorithm(CellularEvolutionaryHyperparameters hyperparameters) : IEvolutionaryAlgorithm
{
    private readonly CellularEvolutionaryHyperparameters _hyperparameters = hyperparameters ?? throw new ArgumentNullException(nameof(hyperparameters));

    /// <summary>
    /// Опциональный обратный вызов для мониторинга каждого внутреннего поколения локальной эволюции.
    /// Передает номер поколения (1..generationCount) и снимок особей.
    /// </summary>
    public Action<int, IReadOnlyList<Individual>>? OnGenerationCompleted { get; set; }

    /// <inheritdoc />
    public Individual[] Evolve(
        IReadOnlyList<Individual> individuals,
        int generationCount,
        Func<IReadOnlyList<double>, double> evaluateFitness)
    {
        ArgumentNullException.ThrowIfNull(individuals);
        ArgumentNullException.ThrowIfNull(evaluateFitness);

        if (individuals.Count == 0 || generationCount <= 0)
            return individuals.ToArray();

        if (individuals.Count == 1)
            return [individuals[0]];

        var neighborIndices = BuildGraphNeighborhoodIndices(individuals.Count, _hyperparameters.K);

        var currentIndividuals = individuals.ToArray();
        var searchSpace = _hyperparameters.SearchSpace;
        var dimensions = searchSpace.Dimensions;
        var pc = _hyperparameters.Pc;
        var pm = _hyperparameters.Pm ?? (1.0 / dimensions);
        var alpha = _hyperparameters.Alpha;
        var tournamentSize = _hyperparameters.T;

        for (var gen = 0; gen < generationCount; gen++)
        {
            var sigmaVector = CalculateClusterSigmaVector(currentIndividuals, dimensions, _hyperparameters.C, searchSpace, _hyperparameters.MinSigma);
            var nextIndividuals = new Individual[currentIndividuals.Length];

            for (var i = 0; i < currentIndividuals.Length; i++)
            {
                var center = currentIndividuals[i];
                var cellNeighbors = neighborIndices[i];

                var p1 = SelectParentByTournament(currentIndividuals, i, cellNeighbors, tournamentSize);
                var p2 = SelectParentByTournament(currentIndividuals, i, cellNeighbors, tournamentSize);

                var trialPosition = GenerateOffspringPosition(p1, p2, dimensions, pc, pm, alpha, sigmaVector, searchSpace);
                var trialFitness = evaluateFitness(trialPosition);

                nextIndividuals[i] = trialFitness <= center.Fitness
                    ? new Individual(trialPosition, trialFitness)
                    : center;
            }

            currentIndividuals = nextIndividuals;
            OnGenerationCompleted?.Invoke(gen + 1, currentIndividuals);
        }

        return currentIndividuals;
    }

    /// <summary>
    /// Построение окрестностей графа структуры популяции, где каждый узел соединяется с k случайными соседями.
    /// </summary>
    private static int[][] BuildGraphNeighborhoodIndices(int count, int k)
    {
        var actualK = Math.Clamp(k, 1, Math.Max(1, count - 1));
        var result = new int[count][];
        var pool = new int[count - 1];

        for (var i = 0; i < count; i++)
        {
            var idx = 0;
            for (var j = 0; j < count; j++)
                if (j != i)
                    pool[idx++] = j;

            for (var step = 0; step < actualK; step++)
            {
                var swapIdx = step + StochasticsUtility.NextInt(pool.Length - step);
                (pool[step], pool[swapIdx]) = (pool[swapIdx], pool[step]);
            }

            var neighbors = new int[actualK];
            Array.Copy(pool, neighbors, actualK);
            result[i] = neighbors;
        }

        return result;
    }

    /// <summary>
    /// Турнирный отбор одного родителя из локальной окрестности клетки (включая саму центральную особь).
    /// </summary>
    private static Individual SelectParentByTournament(
        Individual[] individuals,
        int centerIndex,
        int[] neighbors,
        int tournamentSize)
    {
        var poolSize = neighbors.Length + 1;
        var actualTournamentSize = Math.Min(tournamentSize, poolSize);

        var bestCandidate = StochasticsUtility.NextInt(poolSize);
        var bestIdx = bestCandidate == 0 ? centerIndex : neighbors[bestCandidate - 1];
        var bestFitness = individuals[bestIdx].Fitness;

        for (var t = 1; t < actualTournamentSize; t++)
        {
            var candidate = StochasticsUtility.NextInt(poolSize);
            var idx = candidate == 0 ? centerIndex : neighbors[candidate - 1];
            if (individuals[idx].Fitness < bestFitness)
            {
                bestFitness = individuals[idx].Fitness;
                bestIdx = idx;
            }
        }

        return individuals[bestIdx];
    }

    /// <summary>
    /// Вычисление вектора шагов мутации sigma_j, пропорционального текущему пространственному размеру кластера:
    /// sigma_j = max(c * (max_{i in Cluster} x_{ij} - min_{i in Cluster} x_{ij}), minSigma).
    /// </summary>
    private static double[] CalculateClusterSigmaVector(
        Individual[] individuals,
        int dimensions,
        double c,
        SearchSpace searchSpace,
        double? minSigma)
    {
        var sigma = new double[dimensions];
        for (var j = 0; j < dimensions; j++)
        {
            var min = individuals[0].Position[j];
            var max = min;
            for (var i = 1; i < individuals.Length; i++)
            {
                var val = individuals[i].Position[j];
                if (val < min) min = val;
                else if (val > max) max = val;
            }

            var clusterSpread = max - min;
            var globalSpan = searchSpace.Bounds[j].Max - searchSpace.Bounds[j].Min;
            var effectiveSpread = clusterSpread > 1e-12 ? clusterSpread : 1e-4 * globalSpan;
            var calculatedSigma = c * effectiveSpread;
            var minAllowed = minSigma ?? (c * globalSpan);
            sigma[j] = Math.Max(calculatedSigma, minAllowed);
        }

        return sigma;
    }

    /// <summary>
    /// Генерация координат потомка: вещественное скрещивание BLX-alpha с вероятностью Pc
    /// и покоординатная векторная мутация с шагом sigma_j * eps_j (пропорциональным размеру кластера) с вероятностью Pm.
    /// </summary>
    private static double[] GenerateOffspringPosition(
        Individual p1,
        Individual p2,
        int dimensions,
        double pc,
        double pm,
        double alpha,
        double[] sigmaVector,
        SearchSpace searchSpace)
    {
        var trialPosition = new double[dimensions];
        var fixedDim = StochasticsUtility.NextInt(dimensions);

        for (var j = 0; j < dimensions; j++)
        {
            var v1 = p1.Position[j];
            var v2 = p2.Position[j];

            if (j == fixedDim || StochasticsUtility.NextDouble() < pc)
            {
                var min = Math.Min(v1, v2);
                var max = Math.Max(v1, v2);
                var range = max - min;
                var lower = min - alpha * range;
                var upper = max + alpha * range;
                trialPosition[j] = lower + StochasticsUtility.NextDouble() * (upper - lower);
            }
            else
                trialPosition[j] = v1;

            if (StochasticsUtility.NextDouble() < pm)
            {
                var eps = StochasticsUtility.GenerateNormalDistribution(0.0, 1.0);
                trialPosition[j] += sigmaVector[j] * eps;
            }
        }

        return searchSpace.Clamp(trialPosition);
    }
}
