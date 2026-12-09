using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Неизменяемый результат анализа сигнала, связывающий исходный сигнал с коллекцией найденных маркеров.
    /// </summary>
    public sealed class SignalAnalysisResult
    {
        private readonly List<SignalMarker> _markers;

        /// <summary>
        /// Создаёт результат анализа сигнала.
        /// </summary>
        /// <param name="signal">Анализируемый сигнал.</param>
        /// <param name="markers">Коллекция маркеров, найденных в данном сигнале.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="signal"/>, <paramref name="markers"/> или любой элемент <paramref name="markers"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс любого маркера не меньше длины <c>signal.Data</c>.</exception>
        public SignalAnalysisResult(SingleChannelSignal signal, IEnumerable<SignalMarker> markers)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal), "Сигнал не может быть null.");
            if (markers == null)
                throw new ArgumentNullException(nameof(markers), "Коллекция маркеров не может быть null.");

            // Копируем маркеры во внутренний список, чтобы внешние изменения исходной коллекции не влияли на результат.
            List<SignalMarker> copy = new List<SignalMarker>();
            foreach (SignalMarker marker in markers)
            {
                if (marker == null)
                    throw new ArgumentNullException(nameof(markers), "Коллекция маркеров не должна содержать null.");
                if (marker.SampleIndex >= signal.Data.Length)
                    throw new ArgumentOutOfRangeException(nameof(markers), "Индекс маркера выходит за пределы длины сигнала.");

                copy.Add(marker);
            }

            Signal = signal;
            _markers = copy;
            Markers = _markers.AsReadOnly();
        }

        /// <summary>
        /// Возвращает ссылку на проанализированный сигнал.
        /// </summary>
        public SingleChannelSignal Signal { get; }

        /// <summary>
        /// Возвращает доступную только для чтения коллекцию найденных маркеров.
        /// </summary>
        public IReadOnlyList<SignalMarker> Markers { get; }
    }
}
