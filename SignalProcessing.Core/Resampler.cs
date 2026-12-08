using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет пересчёт (ресамплинг) одномерного сигнала на новую частоту квантования методом линейной интерполяции.
    /// </summary>
    public static class Resampler
    {
        /// <summary>
        /// Пересчитывает сигнал на заданную новую частоту квантования с помощью линейной интерполяции между соседними отсчётами.
        /// </summary>
        /// <param name="signal">Исходный сигнал.</param>
        /// <param name="newFrequency">Новая частота квантования, Гц (должна быть положительной).</param>
        /// <returns>Новый экземпляр <see cref="SingleChannelSignal"/> с частотой <paramref name="newFrequency"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="signal"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="newFrequency"/> не является конечным положительным числом.</exception>
        public static SingleChannelSignal Resample(SingleChannelSignal signal, float newFrequency)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal), "Исходный сигнал не может быть null.");
            if (newFrequency <= 0f || float.IsNaN(newFrequency) || float.IsInfinity(newFrequency))
                throw new ArgumentOutOfRangeException(nameof(newFrequency), "Новая частота квантования должна быть положительным числом.");

            float[] source = signal.Data;
            int sourceCount = source.Length;

            // Особый случай: пустой сигнал возвращается пустым с новой частотой.
            if (sourceCount == 0)
                return new SingleChannelSignal(new float[0], newFrequency);

            // Особый случай: сигнал из одного отсчёта содержит только момент времени t = 0.
            if (sourceCount == 1)
                return new SingleChannelSignal(new[] { source[0] }, newFrequency);

            double oldFreq = signal.Frequency;
            double targetFreq = newFrequency;

            // Шаг 1: вычисляем число отсчётов результата с поправкой 1e-6 от ошибок округления.
            int newCount = (int)Math.Floor((sourceCount - 1) * targetFreq / oldFreq + 1e-6) + 1;
            float[] result = new float[newCount];

            // Шаги 2 и 3: вычисляем дробную позицию в исходном сигнале и линейно интерполируем значение.
            for (int j = 0; j < newCount; j++)
            {
                double position = j * oldFreq / targetFreq;
                int k = (int)Math.Floor(position);

                if (k >= sourceCount - 1)
                {
                    result[j] = source[sourceCount - 1];
                }
                else
                {
                    double alpha = position - k;
                    result[j] = (float)(source[k] + alpha * (source[k + 1] - source[k]));
                }
            }

            return new SingleChannelSignal(result, newFrequency);
        }
    }
}
