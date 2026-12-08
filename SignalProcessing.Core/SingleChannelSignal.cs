using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Представляет одномерный дискретный сигнал с заданной частотой квантования и массивом отсчётов.
    /// </summary>
    public class SingleChannelSignal
    {
        /// <summary>
        /// Создаёт новый экземпляр одномерного сигнала.
        /// </summary>
        /// <param name="freq">Частота квантования сигнала, Гц.</param>
        /// <param name="value">Массив значений отсчётов сигнала в условных единицах.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="value"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="freq"/> не является конечным положительным числом.</exception>
        public SingleChannelSignal(float freq, float[] value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value), "Массив отсчётов сигнала не может быть null.");
            if (freq <= 0f || float.IsNaN(freq) || float.IsInfinity(freq))
                throw new ArgumentOutOfRangeException(nameof(freq), "Частота квантования должна быть положительным числом.");

            Freq = freq;
            Value = value;
        }

        /// <summary>
        /// Возвращает частоту квантования сигнала, Гц.
        /// </summary>
        public float Freq { get; }

        /// <summary>
        /// Возвращает массив значений отсчётов сигнала.
        /// </summary>
        public float[] Value { get; }

        /// <summary>
        /// Вычисляет массив моментов времени для каждого отсчёта сигнала, с.
        /// </summary>
        public float[] TimeTick
        {
            get
            {
                // Для каждого индекса i момент времени равен i / Freq.
                float[] timeTick = new float[Value.Length];
                for (int i = 0; i < Value.Length; i++)
                {
                    timeTick[i] = i / Freq;
                }
                return timeTick;
            }
        }
    }
}
