using System;
using System.Collections.Generic;
using System.Linq;

namespace SignalProcessing.Core
{
    // Этот статический класс выполняет офлайн-фильтрацию сигнала скользящим средним.
    public static class OfflineFilter
    {
        public static float[] Filter(float[] data, int windowSize)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Массив отсчётов не может быть null.");
            if (windowSize <= 0 || windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize), "Размер окна должен быть положительным нечётным числом.");
            if (data.Length == 0)
                return new float[0];

            // Расширяем сигнал слева первым значением, а справа — последним.
            int halfWindow = (windowSize - 1) / 2;
            IEnumerable<float> leftPad = Enumerable.Range(0, halfWindow).Select(_ => data[0]);
            IEnumerable<float> rightPad = Enumerable.Range(0, halfWindow).Select(_ => data[data.Length - 1]);
            float[] padded = leftPad.Concat(data).Concat(rightPad).ToArray();

            float[] filtered = new float[data.Length];

            // Для каждого отсчёта вычисляем среднее арифметическое по окну длины windowSize.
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
