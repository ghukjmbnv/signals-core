using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Представляет одномерный дискретный сигнал с массивом отсчётов и частотой квантования.
    /// </summary>
    public class SingleChannelSignal
    {
        /// <summary>
        /// Создаёт новый экземпляр одномерного сигнала.
        /// </summary>
        /// <param name="data">Массив значений отсчётов сигнала (допускается пустой массив).</param>
        /// <param name="frequency">Частота квантования сигнала, Гц (должна быть положительной).</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="data"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="frequency"/> не является конечным положительным числом.</exception>
        public SingleChannelSignal(float[] data, float frequency)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Массив отсчётов сигнала не может быть null.");
            if (frequency <= 0f || float.IsNaN(frequency) || float.IsInfinity(frequency))
                throw new ArgumentOutOfRangeException(nameof(frequency), "Частота квантования должна быть положительным числом.");

            Data = data;
            Frequency = frequency;
        }

        /// <summary>
        /// Возвращает массив значений отсчётов сигнала.
        /// </summary>
        public float[] Data { get; }

        /// <summary>
        /// Возвращает частоту квантования сигнала, Гц.
        /// </summary>
        public float Frequency { get; }
    }
}
