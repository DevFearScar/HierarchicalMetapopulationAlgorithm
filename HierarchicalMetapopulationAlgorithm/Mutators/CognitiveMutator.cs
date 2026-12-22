namespace Hma;

/// <summary>
/// Компонент локальной эволюции кластеров и когнитивного рассеяния застойных субпопуляций.
/// Выполняет N поколений эволюции по каждому кластеру независимо,
/// затем оценивает разнообразие кластеров: если кластер застойный,
/// лучшие решения всех кластеров сохраняются, часть оставшихся точек рассеивается вдоль случайных траекторий
/// к N лучшим особям (лидерам наиболее приспособленных кластеров), а остальные рассеиваются случайно по всему пространству поиска.
/// Точки перспективных кластеров переносятся в следующую популяцию без изменений.
/// </summary>
internal sealed class CognitiveMutator(
    Settings settings,
    IFitnessFunction fitnessFunction,
    IEvolutionaryAlgorithm evolutionaryAlgorithm)
{
    private readonly Settings _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    private readonly IFitnessFunction _fitnessFunction = fitnessFunction ?? throw new ArgumentNullException(nameof(fitnessFunction));
    private readonly IEvolutionaryAlgorithm _evolutionaryAlgorithm = evolutionaryAlgorithm ?? throw new ArgumentNullException(nameof(evolutionaryAlgorithm));

    /// <summary>
    /// Применение локальной эволюции по каждому кластеру, категоризация застойных кластеров
    /// со 100% рассеянием и перенос стабильных кластеров в следующее поколение.
    /// </summary>
    public CognitiveMutatorResult Mutate(Population currentPopulation, IReadOnlyList<Cluster> clusters)
    {
        ArgumentNullException.ThrowIfNull(currentPopulation);
        ArgumentNullException.ThrowIfNull(clusters);

        if (clusters.Count == 0)
            throw new InvalidOperationException("Количество сформированных кластеров не может быть равно нулю.");

        var evolvedClusters = EvolveClusters(clusters, currentPopulation.Count);

        var avgClustersFitness = evolvedClusters.Average(c => c.AverageFitness);
        var avgClustersStdDev = evolvedClusters.Average(c => c.FitnessStdDev);
        var avgClustersDensity = evolvedClusters.Average(c => c.Density);
        var avgClustersPairwiseDistance = evolvedClusters.Average(c => c.AveragePairwiseDistance);

        var categories = CategorizeClusters(
            clusters,
            evolvedClusters,
            _settings.GeometricDispersionThreshold,
            _settings.RelativeImprovementThreshold);

        var scatteredIndividuals = new List<ScatteredIndividualInfo>();
        var resultPopulation = MutateClusters(evolvedClusters, categories, currentPopulation.Count, scatteredIndividuals);

        return new CognitiveMutatorResult
        {
            ResultPopulation = resultPopulation,
            Clusters = evolvedClusters,
            AverageClustersFitness = avgClustersFitness,
            AverageClustersStdDev = avgClustersStdDev,
            AverageClustersDensity = avgClustersDensity,
            AverageClustersPairwiseDistance = avgClustersPairwiseDistance,
            ClusterCategories = categories,
            ScatteredIndividuals = scatteredIndividuals
        };
    }

    /// <summary>
    /// Выполняет локальную эволюцию для каждого кластера через IEvolutionaryAlgorithm.
    /// Алгоритм эволюции вызывается один раз на кластер с передачей целевого числа поколений.
    /// </summary>
    private List<Cluster> EvolveClusters(IReadOnlyList<Cluster> clusters, int totalPopulationCount)
    {
        var evolvedClusters = new List<Cluster>(clusters.Count);
        for (var i = 0; i < clusters.Count; i++)
        {
            var evolvedIndividuals = _evolutionaryAlgorithm.Evolve(clusters[i].Individuals, _settings.EvolutionGenerations, EvaluateFitness);
            evolvedClusters.Add(new Cluster(evolvedIndividuals, totalPopulationCount));
        }

        return evolvedClusters;
    }

    /// <summary>
    /// Категоризирует кластеры на перспективные и застойные.
    /// </summary>
    private static ClusterCategory[] CategorizeClusters(
        IReadOnlyList<Cluster> initialClusters,
        IReadOnlyList<Cluster> evolvedClusters,
        double tauD,
        double tauF)
    {
        var categories = new ClusterCategory[evolvedClusters.Count];
        for (var i = 0; i < evolvedClusters.Count; i++)
        {
            var evolvedCluster = evolvedClusters[i];
            var initialCluster = initialClusters[i];

            var isGeometricallyClose = evolvedCluster.AveragePairwiseDistance < tauD;

            var fOld = initialCluster.BestIndividual.Fitness;
            var fNew = evolvedCluster.BestIndividual.Fitness;
            var deltaF = Math.Max(0.0, fOld - fNew);
            var denominator = Math.Max(1.0, Math.Abs(fOld));
            var relativeImprovement = deltaF / denominator;

            var isFitnessStagnant = relativeImprovement < tauF;

            categories[i] = isGeometricallyClose && isFitnessStagnant
                ? ClusterCategory.Unpromising
                : ClusterCategory.Promising;
        }

        return categories;
    }

    /// <summary>
    /// Формирует новую популяцию: элитные особи кластеров сохраняются,
    /// застойные кластеры рассеиваются (доля вдоль случайных траекторий к N лучшим особям, остальные глобально),
    /// а перспективные кластеры переносятся без изменений.
    /// </summary>
    private Population MutateClusters(
        IReadOnlyList<Cluster> clusters,
        ClusterCategory[] categories,
        int totalPopulationCount,
        List<ScatteredIndividualInfo> scatteredIndividuals)
    {
        var nextIndividuals = new List<Individual>(totalPopulationCount);
        var searchSpace = _settings.SearchSpace;
        var centerProb = Math.Clamp(_settings.ClusterCenterMutationProbability, 0.0, 1.0);
        var dimensions = searchSpace.Dimensions;

        var topCount = Math.Max(1, _settings.TopIndividualsTrajectoryCount);
        var targetLeaders = clusters
            .OrderBy(c => c.BestIndividual.Fitness)
            .Take(topCount)
            .Select(c => c.BestIndividual)
            .ToList();

        for (var i = 0; i < clusters.Count; i++)
        {
            var cluster = clusters[i];
            foreach (var ind in cluster.Individuals)
            {
                if (ind == cluster.BestIndividual)
                {
                    nextIndividuals.Add(ind);
                    continue;
                }

                if (categories[i] == ClusterCategory.Unpromising)
                {
                    if (StochasticsUtility.NextDouble() < centerProb)
                    {
                        var targetInd = targetLeaders[StochasticsUtility.NextInt(targetLeaders.Count)];
                        var isSelfCluster = cluster.Individuals.Contains(targetInd);
                        var alpha = StochasticsUtility.NextDouble();
                        var newPos = new double[dimensions];

                        for (var d = 0; d < dimensions; d++)
                        {
                            var noise = isSelfCluster
                                ? StochasticsUtility.GenerateNormalDistribution(0.0, 1.0)
                                : StochasticsUtility.GenerateNormalDistribution(0.0, _settings.TrajectoryNoiseScale);
                            var direction = isSelfCluster ? 0.0 : targetInd.Position[d] - cluster.Center[d];
                            newPos[d] = cluster.Center[d] + alpha * direction + noise;
                        }

                        var newPosition = searchSpace.Clamp(newPos);
                        var newFitness = EvaluateFitness(newPosition);
                        nextIndividuals.Add(new Individual(newPosition, newFitness));

                        scatteredIndividuals.Add(new ScatteredIndividualInfo
                        {
                            ClusterId = i,
                            OriginalPosition = ind.Position.ToArray(),
                            OriginalFitness = ind.Fitness,
                            NewPosition = newPosition.ToArray(),
                            NewFitness = newFitness,
                            IsCenterMutation = true
                        });
                    }
                    else
                    {
                        var newPosition = searchSpace.GenerateRandomPosition();
                        var newFitness = EvaluateFitness(newPosition);
                        nextIndividuals.Add(new Individual(newPosition, newFitness));

                        scatteredIndividuals.Add(new ScatteredIndividualInfo
                        {
                            ClusterId = i,
                            OriginalPosition = ind.Position.ToArray(),
                            OriginalFitness = ind.Fitness,
                            NewPosition = newPosition.ToArray(),
                            NewFitness = newFitness,
                            IsCenterMutation = false
                        });
                    }
                }
                else
                    nextIndividuals.Add(ind);
            }
        }

        return new Population(nextIndividuals.ToArray());
    }



    /// <summary>
    /// Вычисление значения целевой функции с проверкой на неотрицательность.
    /// </summary>
    private double EvaluateFitness(IReadOnlyList<double> position)
    {
        var fitness = _fitnessFunction.Evaluate(position);
        if (fitness < 0.0)
            throw new InvalidOperationException(
                $"Значение целевой функции не может быть отрицательным (получено: {fitness}). " +
                "Функция оптимизации должна быть неотрицательной и стремиться к нулю.");

        return fitness;
    }
}
