using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генерирует линейный сигнал по формуле y(t) = k * t + b.
    /// </summary>
    public sealed class LineGenerator : ISignalGenerator
    {
        private readonly float _k;
        private readonly float _b;

        /// <summary>
        /// Инициализирует генератор линейного сигнала.
        /// </summary>
        /// <param name="k">Угловой коэффициент наклона прямой.</param>
        /// <param name="b">Свободный член (значение в момент времени t = 0).</param>
        public LineGenerator(float k, float b)
        {
            _k = k;
            _b = b;
        }

        /// <summary>
        /// Генерирует линейный сигнал на заданной сетке отсчётов.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации сигнала.</param>
        /// <returns>Сгенерированный линейный сигнал.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="sampling"/> равен <c>null</c>.</exception>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling), "Параметры дискретизации не могут быть null.");

            float[] data = new float[sampling.SampleCount];
            for (int i = 0; i < data.Length; i++)
            {
                float t = sampling.TimeAt(i);
                data[i] = _k * t + _b;
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
