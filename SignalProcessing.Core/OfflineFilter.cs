using System;
using System.Collections.Generic;
using System.Linq;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет офлайн-фильтрацию одномерного сигнала методом скользящего среднего.
    /// </summary>
    public static class OfflineFilter
    {
        /// <summary>
        /// Фильтрует массив отсчётов симметричным окном скользящего среднего с продлением крайних значений.
        /// </summary>
        /// <param name="data">Исходный массив отсчётов сигнала.</param>
        /// <param name="windowSize">Размер окна фильтрации в отсчётах (положительное нечётное число).</param>
        /// <returns>Новый массив отфильтрованных отсчётов той же длины.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="data"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="windowSize"/> не положителен или чётен.</exception>
        public static float[] Filter(float[] data, int windowSize)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Массив отсчётов не может быть null.");
            if (windowSize <= 0 || windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize), "Размер окна должен быть положительным нечётным числом.");
            if (data.Length == 0)
                return new float[0];

            // Расширяем сигнал слева копиями первого отсчёта, справа — копиями последнего.
            int halfWindow = (windowSize - 1) / 2;
            IEnumerable<float> leftPad = Enumerable.Range(0, halfWindow).Select(_ => data[0]);
            IEnumerable<float> rightPad = Enumerable.Range(0, halfWindow).Select(_ => data[data.Length - 1]);
            float[] padded = leftPad.Concat(data).Concat(rightPad).ToArray();

            float[] filtered = new float[data.Length];

            // Считаем среднее в окне для каждого исходного отсчёта.
            for (int i = 0; i < data.Length; i++)
            {
                double sum = 0.0;
                for (int j = i; j < i + windowSize; j++)
                {
                    sum += padded[j];
                }
                filtered[i] = (float)(sum / windowSize);
            }

            return filtered;
        }
    }
}
