namespace Hma;

/// <summary>
/// Базовый интерфейс результата этапа выполнения мультипопуляционного алгоритма.
/// </summary>
public interface IProcessResult
{
    /// <summary>
    /// Номер глобального цикла алгоритма.
    /// </summary>
    int Cycle { get; set; }
}
