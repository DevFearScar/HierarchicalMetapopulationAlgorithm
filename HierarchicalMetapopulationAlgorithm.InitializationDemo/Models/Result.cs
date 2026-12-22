namespace Hma.InitializationDemo;

/// <summary>
/// Запись результата одного независимого запуска метода на тестовой функции.
/// </summary>
public sealed record RawRunRecord(
    string FunctionName,
    string Method,
    int RunIndex,
    double Fitness500,
    double Fitness1000,
    double Fitness1500);

/// <summary>
/// Сводная статистика (среднее и стандартное отклонение) по серии запусков.
/// </summary>
public sealed record MethodSummaryStat(double Av, double Sd);

/// <summary>
/// Результаты этапа сравнения стратегий инициализации DE (DE-RI, DE-OP, DE-CM, DE-DU, DE-MH).
/// Хранит сырые результаты всех прогонов и агрегированные статистики в памяти без записи на диск.
/// </summary>
public sealed class Result(
    int dimensions,
    int populationSize,
    int numberOfRuns,
    string[] functionNames,
    string[] methodHeaders,
    Dictionary<string, Dictionary<string, MethodSummaryStat>> summary500,
    Dictionary<string, Dictionary<string, MethodSummaryStat>> summary1000,
    Dictionary<string, Dictionary<string, MethodSummaryStat>> summary1500,
    List<RawRunRecord> rawRuns)
{
    /// <summary>
    /// Размерность тестовых функций.
    /// </summary>
    public int Dimensions { get; } = dimensions;

    /// <summary>
    /// Размер популяции.
    /// </summary>
    public int PopulationSize { get; } = populationSize;

    /// <summary>
    /// Количество независимых прогонов на каждый метод.
    /// </summary>
    public int NumberOfRuns { get; } = numberOfRuns;

    /// <summary>
    /// Список тестируемых функций в каноническом порядке.
    /// </summary>
    public string[] FunctionNames { get; } = functionNames;

    /// <summary>
    /// Список сравниваемых методов инициализации.
    /// </summary>
    public string[] MethodHeaders { get; } = methodHeaders;

    /// <summary>
    /// Сводная статистика на бюджете 500 поколений.
    /// </summary>
    public Dictionary<string, Dictionary<string, MethodSummaryStat>> Summary500 { get; } = summary500;

    /// <summary>
    /// Сводная статистика на бюджете 1000 поколений.
    /// </summary>
    public Dictionary<string, Dictionary<string, MethodSummaryStat>> Summary1000 { get; } = summary1000;

    /// <summary>
    /// Сводная статистика на бюджете 1500 поколений.
    /// </summary>
    public Dictionary<string, Dictionary<string, MethodSummaryStat>> Summary1500 { get; } = summary1500;

    /// <summary>
    /// Подробные результаты каждого отдельного запуска (для построения боксплотов).
    /// </summary>
    public List<RawRunRecord> RawRuns { get; } = rawRuns;
}
