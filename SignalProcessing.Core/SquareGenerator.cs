using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генерирует прямоугольный периодический сигнал (меандр) с заданной скважностью.
    /// </summary>
    public sealed class SquareGenerator : ISignalGenerator
    {
        private readonly float _period;
        private readonly float _phase;
        private readonly float _amplitude;
        private readonly float _dutyCycle;

        /// <summary>
        /// Инициализирует генератор прямоугольного сигнала (меандра).
        /// </summary>
        /// <param name="period">Период колебаний, с (строго положительное число).</param>
        /// <param name="phase">Фазовый сдвиг, с.</param>
        /// <param name="amplitude">Амплитуда сигнала.</param>
        /// <param name="dutyCycle">Коэффициент заполнения в интервале (0, 1).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="period"/> не положителен или <paramref name="dutyCycle"/> вне (0, 1).</exception>
        public SquareGenerator(float period, float phase, float amplitude, float dutyCycle)
        {
            if (period <= 0f || float.IsNaN(period) || float.IsInfinity(period))
                throw new ArgumentOutOfRangeException(nameof(period), "Период меандра должен быть строго положительным.");
            if (dutyCycle <= 0f || dutyCycle >= 1f || float.IsNaN(dutyCycle))
                throw new ArgumentOutOfRangeException(nameof(dutyCycle), "Коэффициент заполнения должен лежать строго между 0 и 1.");

            _period = period;
            _phase = phase;
            _amplitude = amplitude;
            _dutyCycle = dutyCycle;
        }

        /// <summary>
        /// Генерирует прямоугольный сигнал на заданной сетке отсчётов.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации сигнала.</param>
        /// <returns>Сгенерированный прямоугольный сигнал.</returns>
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
                data[i] = frac < _dutyCycle ? _amplitude : -_amplitude;
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
