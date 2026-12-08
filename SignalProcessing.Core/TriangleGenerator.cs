using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генерирует симметричный треугольный периодический сигнал в диапазоне [-amplitude, +amplitude].
    /// </summary>
    public sealed class TriangleGenerator : ISignalGenerator
    {
        private readonly float _period;
        private readonly float _phase;
        private readonly float _amplitude;

        /// <summary>
        /// Инициализирует генератор треугольного сигнала.
        /// </summary>
        /// <param name="period">Период сигнала, с (строго положительное число).</param>
        /// <param name="phase">Фазовый сдвиг, с.</param>
        /// <param name="amplitude">Амплитуда сигнала.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="period"/> не положителен.</exception>
        public TriangleGenerator(float period, float phase, float amplitude)
        {
            if (period <= 0f || float.IsNaN(period) || float.IsInfinity(period))
                throw new ArgumentOutOfRangeException(nameof(period), "Период треугольного сигнала должен быть строго положительным.");

            _period = period;
            _phase = phase;
            _amplitude = amplitude;
        }

        /// <summary>
        /// Генерирует треугольный сигнал на заданной сетке отсчётов.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации сигнала.</param>
        /// <returns>Сгенерированный треугольный сигнал.</returns>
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
                // Первую половину периода сигнал линейно растёт от -A до +A, вторую — спадает обратно до -A.
                double normalized = frac < 0.5 ? (4.0 * frac - 1.0) : (3.0 - 4.0 * frac);
                data[i] = (float)(_amplitude * normalized);
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
