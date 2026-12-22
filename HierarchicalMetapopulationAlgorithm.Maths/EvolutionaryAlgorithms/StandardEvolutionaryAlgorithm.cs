using Hma;

namespace Hma.Maths;

/// <summary>
/// Стандартный эволюционный алгоритм (Standard Evolutionary Algorithm, SEA).
/// Реализует канонический цикл SEA:
/// 1. Турнирный отбор родителей p1, p2.
/// 2. Непрерывное арифметическое скрещивание: y = alpha * p1 + (1 - alpha) * p2, alpha ~ U(0, 1).
/// 3. Нормальная мутация: y'_j = y_j + sigma * eps_j, eps_j ~ N(0, 1).
/// 4. Элитарная замена (mu + lambda): P_{t+1} = Best_NP(P_t U O_t).
/// </summary>
public sealed class StandardEvolutionaryAlgorithm(StandardEvolutionaryHyperparameters hyperparameters) : IEvolutionaryAlgorithm
{
    private readonly StandardEvolutionaryHyperparameters _hyperparameters = hyperparameters ?? throw new ArgumentNullException(nameof(hyperparameters));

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

        var populationSize = individuals.Count;
        var currentIndividuals = individuals.ToArray();
        var searchSpace = _hyperparameters.SearchSpace;
        var dimensions = searchSpace.Dimensions;
        var pc = _hyperparameters.Pc;
        var pm = _hyperparameters.Pm ?? (1.0 / dimensions);
        var tournamentSize = _hyperparameters.TournamentSize;
        var sigma = _hyperparameters.Sigma;

        var combinedPool = new Individual[populationSize * 2];

        for (var gen = 0; gen < generationCount; gen++)
        {
            var offspring = new Individual[populationSize];

            for (var i = 0; i < populationSize; i++)
            {
                var p1 = TournamentSelect(currentIndividuals, tournamentSize);
                var p2 = TournamentSelect(currentIndividuals, tournamentSize);

                var childPos = new double[dimensions];

                if (StochasticsUtility.NextDouble() < pc)
                {
                    var alpha = StochasticsUtility.NextDouble();
                    for (var d = 0; d < dimensions; d++)
                        childPos[d] = alpha * p1.Position[d] + (1.0 - alpha) * p2.Position[d];
                }
                else
                {
                    for (var d = 0; d < dimensions; d++)
                        childPos[d] = p1.Position[d];
                }

                for (var d = 0; d < dimensions; d++)
                    if (StochasticsUtility.NextDouble() < pm)
                        childPos[d] += sigma * StochasticsUtility.GenerateNormalDistribution(0.0, 1.0);

                var clampedPos = searchSpace.Clamp(childPos);
                var childFitness = evaluateFitness(clampedPos);
                offspring[i] = new Individual(clampedPos, childFitness);
            }

            // Элитарная замена (mu + lambda): Best_NP(P_t U O_t)
            Array.Copy(currentIndividuals, 0, combinedPool, 0, populationSize);
            Array.Copy(offspring, 0, combinedPool, populationSize, populationSize);
            Array.Sort(combinedPool, static (a, b) => a.Fitness.CompareTo(b.Fitness));

            var nextIndividuals = new Individual[populationSize];
            Array.Copy(combinedPool, 0, nextIndividuals, 0, populationSize);
            currentIndividuals = nextIndividuals;

            OnGenerationCompleted?.Invoke(gen + 1, currentIndividuals);
        }

        return currentIndividuals;
    }

    private static Individual TournamentSelect(Individual[] population, int tournamentSize)
    {
        var actualT = Math.Min(tournamentSize, population.Length);
        var bestIdx = StochasticsUtility.NextInt(population.Length);
        var bestFitness = population[bestIdx].Fitness;

        for (var t = 1; t < actualT; t++)
        {
            var candidateIdx = StochasticsUtility.NextInt(population.Length);
            if (population[candidateIdx].Fitness < bestFitness)
            {
                bestFitness = population[candidateIdx].Fitness;
                bestIdx = candidateIdx;
            }
        }

        return population[bestIdx];
    }
}
