namespace Hma;

/// <summary>
/// Неизменяемые параметры мультипопуляционного алгоритма оптимизации (МПА).
/// Содержит только параметры, непосредственно управляющие поведением алгоритма.
/// </summary>
public record Settings
{
    /// <summary>
    /// Размер основной популяции N_POP.
    /// </summary>
    public int PopulationSize { get; init; } = 250;

    /// <summary>
    /// Количество поколений (циклов) кластеров (глобальных жизненных циклов).
    /// </summary>
    public int ClusterGenerations { get; init; } = 5;

    /// <summary>
    /// Количество поколений локальной DE-эволюции по каждому кластеру внутри одного жизненного цикла.
    /// </summary>
    public int EvolutionGenerations { get; init; } = 10;

    /// <summary>
    /// Максимальное количество поколений (итераций) алгоритма (ClusterGenerations * EvolutionGenerations).
    /// </summary>
    public int MaxGenerations { get; init; } = 50;

    /// <summary>
    /// Пороговое значение плотности кластера α для выделения хаб-кластеров.
    /// </summary>
    public double ClusterDensityThreshold { get; init; } = 0.04;

    /// <summary>
    /// Минимальное пороговое количество особей в кластере N_порог (по умолчанию 25, не менее 4 особей для работы DE).
    /// </summary>
    public int MinClusterSize { get; init; } = 25;

    /// <summary>
    /// Максимально допустимая доля пересечения (общих особей) между соседними хаб-кластерами (по умолчанию 0.10, т.е. 10%).
    /// </summary>
    public double MaxClusterOverlap { get; init; } = 0.10;

    /// <summary>
    /// Пороговое значение меры различия (дистанции слияния) Dissimilarity в дендрограмме для завершения формирования кластера.
    /// Если Dissimilarity родительского узла превышает данный порог, расширение кластера прекращается.
    /// По умолчанию: 5.2.
    /// </summary>
    public double DissimilarityThreshold { get; init; } = 5.2;

    /// <summary>
    /// Устаревший параметр второй фазы (удалена из актуальной архитектуры алгоритма).
    /// </summary>
    public int RefinementGenerations { get; init; } = 0;

    /// <summary>
    /// Вероятность кроссинговера (скрещивания) CR в алгоритме дифференциальной эволюции.
    /// </summary>
    public double CrossoverProbability { get; init; } = 0.9;

    /// <summary>
    /// Масштабный весовой коэффициент дифференциальной мутации F в диапазоне [0.0, 2.0].
    /// Рекомендуемое в статье значение: 0.8.
    /// </summary>
    public double DifferentialWeight { get; init; } = 0.8;

    /// <summary>
    /// Доля наименее приспособленных особей кластера, подлежащих замене при когнитивной мутации.
    /// </summary>
    public double WorstIndividualsReplacementRatio { get; init; } = 0.33;

    /// <summary>
    /// Вероятность мутации особи вокруг центра кластера при когнитивной мутации застойных кластеров (по умолчанию 0.40, т.е. 40%).
    /// В противном случае особь генерируется равномерно случайно по всему пространству поиска.
    /// </summary>
    public double ClusterCenterMutationProbability { get; init; } = 0.40;

    /// <summary>
    /// Количество лучших особей (или лидеров лучших кластеров) на конец цикла,
    /// к которым строятся случайные векторы траектории при когнитивном рассеянии застойных кластеров (по умолчанию 3).
    /// </summary>
    public int TopIndividualsTrajectoryCount { get; init; } = 3;

    /// <summary>
    /// Масштаб нормального шума N(0, sigma^2) вдоль траектории при когнитивном рассеянии застойных кластеров (по умолчанию 0.3).
    /// </summary>
    public double TrajectoryNoiseScale { get; init; } = 0.3;

    /// <summary>
    /// Масштаб случайной погрешности (слабого шума), добавляемой к координатам выживших особей нового поколения (по умолчанию 0.001, т.е. 0.1% от диапазона поиска).
    /// Предотвращает вырождение популяции в идентичные копии без дорогостоящей пространственной дедупликации.
    /// При значении 0.0 случайная погрешность отключена (чистый элитный отбор).
    /// </summary>
    public double SurvivorNoiseScale { get; init; } = 0.001;

    /// <summary>
    /// Порог малости геометрического разброса кластера.
    /// </summary>
    public double GeometricDispersionThreshold { get; init; } = 5.0;

    /// <summary>
    /// Порог относительного улучшения целевой функции кластера.
    /// </summary>
    public double RelativeImprovementThreshold { get; init; } = 0.06;

    /// <summary>
    /// Пространство поиска решений с границами диапазонов переменных.
    /// </summary>
    public SearchSpace SearchSpace { get; init; } = new(1, 0.0, 1.0);
}