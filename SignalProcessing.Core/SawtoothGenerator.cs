using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генерирует пилообразный сигнал, линейно нарастающий от -amplitude до +amplitude за один период.
    /// </summary>
    public sealed class SawtoothGenerator : ISignalGenerator
    {
        private readonly float _period;
        private readonly float _phase;
        private readonly float _amplitude;

        /// <summary>
        /// Инициализирует генератор пилообразного сигнала.
        /// </summary>
        /// <param name="period">Период сигнала, с (строго положительное число).</param>
        /// <param name="phase">Фазовый сдвиг, с.</param>
        /// <param name="amplitude">Амплитуда сигнала.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="period"/> не положителен.</exception>
        public SawtoothGenerator(float period, float phase, float amplitude)
        {
            if (period <= 0f || float.IsNaN(period) || float.IsInfinity(period))
                throw new ArgumentOutOfRangeException(nameof(period), "Период пилообразного сигнала должен быть строго положительным.");

            _period = period;
            _phase = phase;
            _amplitude = amplitude;
        }

        /// <summary>
        /// Генерирует пилообразный сигнал на заданной сетке отсчётов.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации сигнала.</param>
        /// <returns>Сгенерированный пилообразный сигнал.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="sampling"/> равен <c>null</c>.</exception>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling), "Параметры дискретизации не могут быть null.");

            float[] data = new float[sampling.SampleCount];
            for (int i = 0; i < data.Length; i++)
            {
                double t = sampling.TimeAt(i);
                double cycle = (t - _phase) / _period;
                double frac = cycle - Math.Floor(cycle);
                data[i] = (float)(_amplitude * (2.0 * frac - 1.0));
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
