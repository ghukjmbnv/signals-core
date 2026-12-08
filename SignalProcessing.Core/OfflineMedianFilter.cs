using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет офлайн-фильтрацию одномерного сигнала медианным фильтром.
    /// </summary>
    public static class OfflineMedianFilter
    {
        /// <summary>
        /// Фильтрует массив отсчётов симметричным медианным окном с продлением крайних значений.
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
                throw new ArgumentOutOfRangeException(nameof(windowSize), "Размер окна медианного фильтра должен быть положительным нечётным числом.");
            if (data.Length == 0)
                return new float[0];

            int halfWindow = (windowSize - 1) / 2;
            float[] result = new float[data.Length];
            float[] window = new float[windowSize];

            // Для каждого отсчёта собираем окно (с повторением границ), сортируем копию и берём середину.
            for (int i = 0; i < data.Length; i++)
            {
                for (int offset = -halfWindow; offset <= halfWindow; offset++)
                {
                    int idx = i + offset;
                    if (idx < 0)
                        idx = 0;
                    else if (idx >= data.Length)
                        idx = data.Length - 1;

                    window[offset + halfWindow] = data[idx];
                }

                Array.Sort(window);
                result[i] = window[halfWindow];
            }

            return result;
        }
    }
}
