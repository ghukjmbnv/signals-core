using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Описывает общие неизменяемые параметры дискретизации сигнала: частоту квантования и длительность.
    /// </summary>
    public sealed class SamplingParameters
    {
        /// <summary>
        /// Создаёт экземпляр параметров дискретизации.
        /// </summary>
        /// <param name="samplingRate">Частота квантования сигнала, Гц (должна быть положительной).</param>
        /// <param name="duration">Длительность сигнала, с (должна быть положительной).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="samplingRate"/> или <paramref name="duration"/> не являются конечными положительными числами.</exception>
        public SamplingParameters(float samplingRate, float duration)
        {
            if (samplingRate <= 0f || float.IsNaN(samplingRate) || float.IsInfinity(samplingRate))
                throw new ArgumentOutOfRangeException(nameof(samplingRate), "Частота квантования должна быть положительным числом.");
            if (duration <= 0f || float.IsNaN(duration) || float.IsInfinity(duration))
                throw new ArgumentOutOfRangeException(nameof(duration), "Длительность сигнала должна быть положительным числом.");

            SamplingRate = samplingRate;
            Duration = duration;
            SampleCount = (int)Math.Round((double)samplingRate * duration);
        }

        /// <summary>
        /// Возвращает частоту квантования сигнала, Гц.
        /// </summary>
        public float SamplingRate { get; }

        /// <summary>
        /// Возвращает длительность сигнала, с.
        /// </summary>
        public float Duration { get; }

        /// <summary>
        /// Возвращает общее число отсчётов сигнала.
        /// </summary>
        public int SampleCount { get; }

        /// <summary>
        /// Вычисляет момент времени для отсчёта с указанным индексом.
        /// </summary>
        /// <param name="index">Индекс отсчёта (начиная с 0).</param>
        /// <returns>Момент времени от начала сигнала, с.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс отрицателен или не меньше <see cref="SampleCount"/>.</exception>
        public float TimeAt(int index)
        {
            if (index < 0 || index >= SampleCount)
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс отсчёта выходит за границы сигнала.");

            return index / SamplingRate;
        }
    }
}
