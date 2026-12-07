using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Содержит операции комбинирования одномерных сигналов: поэлементное суммирование и последовательную склейку.
    /// </summary>
    public static class SignalOperations
    {
        private const float FrequencyTolerance = 1e-5f;

        /// <summary>
        /// Выполняет поэлементное суммирование списка сигналов с совпадающей частотой квантования.
        /// </summary>
        /// <param name="signals">Непустой список исходных сигналов.</param>
        /// <returns>Новый сигнал, длина которого равна максимальной длине среди исходных сигналов.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если список <paramref name="signals"/> равен <c>null</c> или содержит элемент <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если список пуст или частоты сигналов отличаются более чем на 1e-5 Гц.</exception>
        public static SingleChannelSignal Sum(IReadOnlyList<SingleChannelSignal> signals)
        {
            float baseFrequency = ValidateSignals(signals);

            // Определяем наибольшую длину среди всех входных сигналов.
            int maxLength = 0;
            for (int i = 0; i < signals.Count; i++)
            {
                if (signals[i].Data.Length > maxLength)
                    maxLength = signals[i].Data.Length;
            }

            float[] resultData = new float[maxLength];

            // Складываем отсчёты каждого сигнала; за пределами длины короткого сигнала вклад равен нулю.
            for (int i = 0; i < signals.Count; i++)
            {
                float[] currentData = signals[i].Data;
                for (int j = 0; j < currentData.Length; j++)
                {
                    resultData[j] += currentData[j];
                }
            }

            return new SingleChannelSignal(resultData, baseFrequency);
        }

        /// <summary>
        /// Выполняет последовательную склейку сигналов в порядке их следования в списке.
        /// </summary>
        /// <param name="signals">Непустой список исходных сигналов.</param>
        /// <returns>Новый сигнал, длина которого равна сумме длин исходных сигналов.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если список <paramref name="signals"/> равен <c>null</c> или содержит элемент <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если список пуст или частоты сигналов отличаются более чем на 1e-5 Гц.</exception>
        public static SingleChannelSignal Concat(IReadOnlyList<SingleChannelSignal> signals)
        {
            float baseFrequency = ValidateSignals(signals);

            int totalLength = 0;
            for (int i = 0; i < signals.Count; i++)
            {
                totalLength += signals[i].Data.Length;
            }

            float[] resultData = new float[totalLength];
            int offset = 0;

            // Копируем массивы отсчётов подряд в результирующий массив.
            for (int i = 0; i < signals.Count; i++)
            {
                float[] currentData = signals[i].Data;
                Array.Copy(currentData, 0, resultData, offset, currentData.Length);
                offset += currentData.Length;
            }

            return new SingleChannelSignal(resultData, baseFrequency);
        }

        // Метод проверяет список сигналов на null, пустоту, наличие null-элементов и совпадение частот.
        private static float ValidateSignals(IReadOnlyList<SingleChannelSignal> signals)
        {
            if (signals == null)
                throw new ArgumentNullException(nameof(signals), "Список сигналов не может быть null.");
            if (signals.Count == 0)
                throw new ArgumentException("Список сигналов не может быть пустым.", nameof(signals));

            for (int i = 0; i < signals.Count; i++)
            {
                if (signals[i] == null)
                    throw new ArgumentNullException(nameof(signals), $"Сигнал с индексом {i} равен null.");
            }

            float baseFrequency = signals[0].Frequency;
            for (int i = 1; i < signals.Count; i++)
            {
                float currentFrequency = signals[i].Frequency;
                if (Math.Abs(currentFrequency - baseFrequency) > FrequencyTolerance)
                {
                    throw new ArgumentException(
                        $"Частоты сигналов не совпадают: {baseFrequency} Гц и {currentFrequency} Гц.",
                        nameof(signals));
                }
            }

            return baseFrequency;
        }
    }
}
