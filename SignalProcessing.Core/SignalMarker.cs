using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Неизменяемое описание маркера события в сигнале: индекс отсчёта и направление пересечения порога.
    /// </summary>
    public sealed class SignalMarker
    {
        /// <summary>
        /// Создаёт маркер события в сигнале.
        /// </summary>
        /// <param name="sampleIndex">Индекс отсчёта сигнала (начиная с 0).</param>
        /// <param name="direction">Направление пересечения порога.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="sampleIndex"/> отрицателен или <paramref name="direction"/> не определено в <see cref="CrossingDirection"/>.</exception>
        public SignalMarker(int sampleIndex, CrossingDirection direction)
        {
            if (sampleIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(sampleIndex), "Индекс отсчёта маркера не может быть отрицательным.");
            if (!Enum.IsDefined(typeof(CrossingDirection), direction))
                throw new ArgumentOutOfRangeException(nameof(direction), "Задано недопустимое направление пересечения порога.");

            SampleIndex = sampleIndex;
            Direction = direction;
        }

        /// <summary>
        /// Возвращает индекс отсчёта сигнала (начиная с 0).
        /// </summary>
        public int SampleIndex { get; }

        /// <summary>
        /// Возвращает направление пересечения порога.
        /// </summary>
        public CrossingDirection Direction { get; }
    }
}
