using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Анализатор пересечений заданного порогового уровня, уведомляющий подписчиков через событие <see cref="MarkerDetected"/>.
    /// </summary>
    public sealed class ThresholdAnalyzer
    {
        /// <summary>
        /// Возникает при обнаружении каждого пересечения сигналом заданного порога.
        /// </summary>
        public event EventHandler<MarkerDetectedEventArgs> MarkerDetected;

        /// <summary>
        /// Просматривает сигнал на предмет пересечений заданного порога вверх и вниз.
        /// </summary>
        /// <param name="signal">Анализируемый одномерный сигнал (исходный массив не изменяется).</param>
        /// <param name="threshold">Пороговое значение сигнала (конечное вещественное число).</param>
        /// <returns>Неизменяемый объект <see cref="SignalAnalysisResult"/> со всеми найденными маркерами.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="signal"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="threshold"/> равен NaN или бесконечности.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если среди отсчётов сигнала встречается NaN или бесконечность.</exception>
        public SignalAnalysisResult Analyze(SingleChannelSignal signal, float threshold)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal), "Сигнал для анализа не может быть null.");
            if (float.IsNaN(threshold) || float.IsInfinity(threshold))
                throw new ArgumentOutOfRangeException(nameof(threshold), "Порог должен быть конечным вещественным числом.");

            float[] data = signal.Data;

            // Проверяем все отсчёты на NaN и бесконечность до начала поиска и генерации событий.
            for (int i = 0; i < data.Length; i++)
            {
                if (float.IsNaN(data[i]) || float.IsInfinity(data[i]))
                {
                    throw new ArgumentException(
                        $"Сигнал содержит некорректное значение (NaN или бесконечность) в отсчёте {i}.",
                        nameof(signal));
                }
            }

            List<SignalMarker> markers = new List<SignalMarker>();

            // Просматриваем соседние пары отсчётов, начиная с индекса 1.
            for (int i = 1; i < data.Length; i++)
            {
                float previous = data[i - 1];
                float current = data[i];

                if (previous < threshold && current >= threshold)
                {
                    SignalMarker marker = new SignalMarker(i, CrossingDirection.Up);
                    markers.Add(marker);
                    MarkerDetected?.Invoke(this, new MarkerDetectedEventArgs(signal, marker));
                }
                else if (previous >= threshold && current < threshold)
                {
                    SignalMarker marker = new SignalMarker(i, CrossingDirection.Down);
                    markers.Add(marker);
                    MarkerDetected?.Invoke(this, new MarkerDetectedEventArgs(signal, marker));
                }
            }

            return new SignalAnalysisResult(signal, markers);
        }
    }
}
