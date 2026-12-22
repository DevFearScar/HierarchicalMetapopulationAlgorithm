namespace Hma;

/// <summary>
/// Информация об особи застойного кластера, подвергнутой когнитивному рассеянию (мутации).
/// </summary>
public sealed class ScatteredIndividualInfo
{
    /// <summary>
    /// Индекс застойного кластера, которому принадлежала особь.
    /// </summary>
    public int ClusterId { get; set; }

    /// <summary>
    /// Исходная позиция худшей особи в застойном кластере до рассеяния.
    /// </summary>
    public double[] OriginalPosition { get; set; } = [];

    /// <summary>
    /// Исходное значение фитнеса особи до рассеяния.
    /// </summary>
    public double OriginalFitness { get; set; }

    /// <summary>
    /// Новая позиция особи после когнитивной мутации.
    /// </summary>
    public double[] NewPosition { get; set; } = [];

    /// <summary>
    /// Новое значение фитнеса особи.
    /// </summary>
    public double NewFitness { get; set; }

    /// <summary>
    /// Флаг: true, если особь была возмущена вокруг центра кластера (по Гауссу);
    /// false, если сгенерирована равномерно случайно по всему пространству поиска.
    /// </summary>
    public bool IsCenterMutation { get; set; }
}
