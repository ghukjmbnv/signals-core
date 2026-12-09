using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Содержит данные события обнаружения маркера пересечения порога, включая вычисленные время и значение отсчёта.
    /// </summary>
    public sealed class MarkerDetectedEventArgs : EventArgs
    {
        /// <summary>
        /// Создаёт аргументы события обнаружения маркера.
        /// </summary>
        /// <param name="signal">Сигнал, в котором обнаружено пересечение.</param>
        /// <param name="marker">Обнаруженный маркер.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="signal"/> или <paramref name="marker"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс маркера не меньше длины <c>signal.Data</c>.</exception>
        public MarkerDetectedEventArgs(SingleChannelSignal signal, SignalMarker marker)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal), "Сигнал не может быть null.");
            if (marker == null)
                throw new ArgumentNullException(nameof(marker), "Маркер не может быть null.");
            if (marker.SampleIndex >= signal.Data.Length)
                throw new ArgumentOutOfRangeException(nameof(marker), "Индекс маркера выходит за пределы массива отсчётов сигнала.");

            Signal = signal;
            Marker = marker;
            // Вычисляем момент времени (с) и значение отсчёта здесь, чтобы обработчики не дублировали формулы.
            Time = marker.SampleIndex / signal.Frequency;
            Value = signal.Data[marker.SampleIndex];
        }

        /// <summary>
        /// Возвращает сигнал, в котором найден маркер.
        /// </summary>
        public SingleChannelSignal Signal { get; }

        /// <summary>
        /// Возвращает найденный маркер пересечения порога.
        /// </summary>
        public SignalMarker Marker { get; }

        /// <summary>
        /// Возвращает момент времени отсчёта маркера от начала сигнала, с.
        /// </summary>
        public float Time { get; }

        /// <summary>
        /// Возвращает значение сигнала в отсчёте маркера.
        /// </summary>
        public float Value { get; }
    }
}
