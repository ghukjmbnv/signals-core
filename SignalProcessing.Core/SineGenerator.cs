using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генерирует синусоидальный сигнал по формуле y(t) = amplitude * sin(2 * pi / period * (t - phase)).
    /// </summary>
    public sealed class SineGenerator : ISignalGenerator
    {
        private readonly float _period;
        private readonly float _phase;
        private readonly float _amplitude;

        /// <summary>
        /// Инициализирует генератор синусоидального сигнала.
        /// </summary>
        /// <param name="period">Период колебаний, с (строго положительное число).</param>
        /// <param name="phase">Фазовый сдвиг по времени, с.</param>
        /// <param name="amplitude">Амплитуда (масштабирующий коэффициент).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="period"/> не является конечным положительным числом.</exception>
        public SineGenerator(float period, float phase, float amplitude)
        {
            if (period <= 0f || float.IsNaN(period) || float.IsInfinity(period))
                throw new ArgumentOutOfRangeException(nameof(period), "Период синусоиды должен быть строго положительным.");

            _period = period;
            _phase = phase;
            _amplitude = amplitude;
        }

        /// <summary>
        /// Генерирует синусоидальный сигнал на заданной сетке отсчётов.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации сигнала.</param>
        /// <returns>Сгенерированный синусоидальный сигнал.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="sampling"/> равен <c>null</c>.</exception>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling), "Параметры дискретизации не могут быть null.");

            float[] data = new float[sampling.SampleCount];
            double angularFrequency = 2.0 * Math.PI / _period;

            for (int i = 0; i < data.Length; i++)
            {
                double t = sampling.TimeAt(i);
                data[i] = (float)(_amplitude * Math.Sin(angularFrequency * (t - _phase)));
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
