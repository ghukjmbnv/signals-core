using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генерирует белый шум с равномерным распределением на отрезке [-range, range].
    /// </summary>
    public sealed class NoiseGenerator : ISignalGenerator
    {
        private readonly float _range;
        private readonly Func<Random> _randomFactory;

        /// <summary>
        /// Инициализирует генератор равномерного белого шума.
        /// </summary>
        /// <param name="range">Размах шума R (неотрицательное число).</param>
        /// <param name="randomFactory">Фабрика источника случайных чисел; при <c>null</c> используется <c>() =&gt; new Random()</c>.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="range"/> отрицателен или не конечен.</exception>
        public NoiseGenerator(float range, Func<Random> randomFactory)
        {
            if (range < 0f || float.IsNaN(range) || float.IsInfinity(range))
                throw new ArgumentOutOfRangeException(nameof(range), "Размах шума должен быть неотрицательным числом.");

            _range = range;
            _randomFactory = randomFactory ?? (() => new Random());
        }

        /// <summary>
        /// Генерирует реализацию белого шума на заданной сетке отсчётов.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации сигнала.</param>
        /// <returns>Сгенерированный шумовой сигнал.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="sampling"/> равен <c>null</c>.</exception>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling), "Параметры дискретизации не могут быть null.");

            Random random = _randomFactory();
            float[] data = new float[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                // Преобразуем равномерное число из [0, 1) в отрезок [-range, range].
                data[i] = (float)(random.NextDouble() * 2.0 * _range - _range);
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
