using Hma;

namespace Hma.Maths;

/// <summary>
/// Реализация дифференциальной эволюции по схеме DE/rand/1/bin с биномиальным скрещиванием
/// и рандомизацией выбора родителей при малом размере субпопуляции (&lt; 4).
/// </summary>
public sealed class DeRoundBindEvolutionaryAlgorithm(DeRoundBinHyperparameters hyperparameters) : IEvolutionaryAlgorithm
{
    private readonly DeRoundBinHyperparameters _hyperparameters = hyperparameters ?? throw new ArgumentNullException(nameof(hyperparameters));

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

        var currentIndividuals = individuals.ToArray();

        for (var gen = 0; gen < generationCount; gen++)
        {
            var nextIndividuals = new Individual[currentIndividuals.Length];

            for (var i = 0; i < currentIndividuals.Length; i++)
            {
                var target = currentIndividuals[i];
                var trialPosition = GeneratePositionV(currentIndividuals, i);
                var trialFitness = evaluateFitness(trialPosition);

                nextIndividuals[i] = trialFitness <= target.Fitness
                    ? new Individual(trialPosition, trialFitness)
                    : target;
            }

            currentIndividuals = nextIndividuals;
            OnGenerationCompleted?.Invoke(gen + 1, currentIndividuals);
        }

        return currentIndividuals;
    }

    /// <summary>
    /// Генерация координат пробного вектора с применением разностной мутации V = C + F * (A - B) и биномиального кроссинговера.
    /// Если в кластере меньше 4 особей, родители выбираются случайно без проверки на уникальность.
    /// </summary>
    private double[] GeneratePositionV(IReadOnlyList<Individual> individuals, int targetIndex)
    {
        var dimensions = _hyperparameters.SearchSpace.Dimensions;
        var target = individuals[targetIndex];

        int r1, r2, r3;
        if (individuals.Count < 4)
        {
            r1 = StochasticsUtility.NextInt(individuals.Count);
            r2 = StochasticsUtility.NextInt(individuals.Count);
            r3 = StochasticsUtility.NextInt(individuals.Count);
        }
        else
        {
            do r1 = StochasticsUtility.NextInt(individuals.Count); while (r1 == targetIndex);
            do r2 = StochasticsUtility.NextInt(individuals.Count); while (r2 == targetIndex || r2 == r1);
            do r3 = StochasticsUtility.NextInt(individuals.Count); while (r3 == targetIndex || r3 == r1 || r3 == r2);
        }

        var a = individuals[r1].Position;
        var b = individuals[r2].Position;
        var c = individuals[r3].Position;

        var trialPosition = new double[dimensions];
        var fixedDim = StochasticsUtility.NextInt(dimensions);
        var f = _hyperparameters.F;
        var cr = _hyperparameters.CR;

        for (var j = 0; j < dimensions; j++)
            trialPosition[j] = j == fixedDim || StochasticsUtility.NextDouble() < cr
                ? c[j] + f * (a[j] - b[j])
                : target.Position[j];

        return _hyperparameters.SearchSpace.Clamp(trialPosition);
    }
}
