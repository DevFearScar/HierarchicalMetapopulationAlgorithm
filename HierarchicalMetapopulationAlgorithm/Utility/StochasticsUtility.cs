namespace Hma;

/// <summary>
/// Стохастические утилиты алгоритма: генерация случайных величин, преобразование Бокса-Мюллера и правило Метрополиса.
/// </summary>
public static class StochasticsUtility
{
    /// <summary>
    /// Получение равномерно распределенного случайного вещественного числа в диапазоне [0.0, 1.0).
    /// </summary>
    public static double NextDouble() => Random.Shared.NextDouble();

    /// <summary>
    /// Получение равномерно распределенного случайного целого числа в диапазоне [0, max).
    /// </summary>
    public static int NextInt(int max) => Random.Shared.Next(max);

    /// <summary>
    /// Расчет вероятности принятия кандидата по правилу Метрополиса для задачи глобальной минимизации:
    /// α = min(1, f(x) / f(y)).
    /// Если кандидат улучшает приспособленность (f(y) <= f(x)), вероятность принятия равна 1.0.
    /// В противном случае вероятность принятия составляет отношение текущего фитнеса к фитнесу кандидата.
    /// </summary>
    /// <param name="currentFitness">Приспособленность текущего решения f(x).</param>
    /// <param name="candidateFitness">Приспособленность решения-кандидата f(y).</param>
    /// <returns>Вероятность принятия кандидата α в диапазоне [0.0, 1.0].</returns>
    public static double CalculateAcceptanceProbability(double currentFitness, double candidateFitness)
    {
        if (candidateFitness <= currentFitness)
            return 1.0;

        if (Math.Abs(candidateFitness) < 1e-15)
            return 0.0;

        var ratio = currentFitness / candidateFitness;
        return Math.Clamp(ratio, 0.0, 1.0);
    }

    /// <summary>
    /// Мутация вектора параметров добавлением случайного шума по закону нормального распределения N(0, 1).
    /// </summary>
    /// <param name="position">Исходный вектор координат решения.</param>
    /// <returns>Новый массив координат после аддитивного нормального возмущения.</returns>
    public static double[] MutateWithNormalDistribution(IReadOnlyList<double> position)
    {
        ArgumentNullException.ThrowIfNull(position);

        var length = position.Count;
        var mutated = new double[length];

        for (var i = 0; i < length; i++)
        {
            mutated[i] = position[i] + GenerateNormalDistribution(0.0, 1.0);
        }

        return mutated;
    }

    /// <summary>
    /// Добавление аддитивного случайного шума (погрешности) по нормальному закону N(0, sigma),
    /// масштабированного относительно диапазона каждого измерения пространства поиска, с последующим ограничением (Clamp).
    /// </summary>
    /// <param name="position">Исходный вектор координат решения.</param>
    /// <param name="searchSpace">Пространство поиска решений с границами измерений.</param>
    /// <param name="noiseScale">Масштаб погрешности (доля от диапазона каждого измерения).</param>
    /// <returns>Новый вектор координат с добавленным шумом, ограниченный пределами пространства поиска.</returns>
    public static double[] AddScaledGaussianNoise(
        IReadOnlyList<double> position,
        SearchSpace searchSpace,
        double noiseScale)
    {
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(searchSpace);

        var dimensions = searchSpace.Dimensions;
        var newPosition = new double[dimensions];

        for (var d = 0; d < dimensions; d++)
        {
            var bound = searchSpace.Bounds[d];
            var range = bound.Max - bound.Min;
            var noise = GenerateNormalDistribution(0.0, range * noiseScale);
            newPosition[d] = position[d] + noise;
        }

        return searchSpace.Clamp(newPosition);
    }

    /// <summary>
    /// Генерация случайного числа с нормальным распределением N(mean, stdDev) методом преобразования Бокса-Мюллера.
    /// </summary>
    /// <param name="mean">Математическое ожидание распределения.</param>
    /// <param name="stdDev">Стандартное отклонение распределения.</param>
    /// <returns>Псевдослучайная величина с заданным нормальным распределением.</returns>
    public static double GenerateNormalDistribution(double mean, double stdDev)
    {
        var u1 = 1.0 - Random.Shared.NextDouble();
        var u2 = 1.0 - Random.Shared.NextDouble();
        var z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        return mean + stdDev * z;
    }

    /// <summary>
    /// Вычисление евклидова расстояния между двумя многомерными точками: d(a, b) = sqrt(sum((a_i - b_i)^2)).
    /// </summary>
    /// <param name="a">Координаты первой точки.</param>
    /// <param name="b">Координаты второй точки.</param>
    /// <returns>Евклидово расстояние.</returns>
    public static double CalculateDistance(IReadOnlyList<double> a, IReadOnlyList<double> b)
    {
        if (a.Count == 0 || b.Count == 0)
            return double.MaxValue;

        var minLength = Math.Min(a.Count, b.Count);
        var sumSquares = 0.0;

        for (var i = 0; i < minLength; i++)
        {
            var diff = a[i] - b[i];
            sumSquares += diff * diff;
        }

        return Math.Sqrt(sumSquares);
    }
}
