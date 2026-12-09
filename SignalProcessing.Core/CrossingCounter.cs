using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Подписчик на событие <see cref="ThresholdAnalyzer.MarkerDetected"/>, подсчитывающий число пересечений порога вверх и вниз.
    /// </summary>
    public sealed class CrossingCounter
    {
        /// <summary>
        /// Возвращает число обнаруженных пересечений порога снизу вверх.
        /// </summary>
        public int UpCount { get; private set; }

        /// <summary>
        /// Возвращает число обнаруженных пересечений порога сверху вниз.
        /// </summary>
        public int DownCount { get; private set; }

        /// <summary>
        /// Возвращает общее число обнаруженных пересечений обоих направлений.
        /// </summary>
        public int TotalCount
        {
            get { return UpCount + DownCount; }
        }

        /// <summary>
        /// Обрабатывает событие обнаружения очередного маркера пересечения порога.
        /// </summary>
        /// <param name="sender">Источник события (анализатор).</param>
        /// <param name="e">Данные обнаруженного маркера.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="e"/> равен <c>null</c>.</exception>
        public void OnMarkerDetected(object sender, MarkerDetectedEventArgs e)
        {
            if (e == null)
                throw new ArgumentNullException(nameof(e), "Данные события маркера не могут быть null.");

            if (e.Marker.Direction == CrossingDirection.Up)
                UpCount++;
            else if (e.Marker.Direction == CrossingDirection.Down)
                DownCount++;
        }

        /// <summary>
        /// Сбрасывает накопленные счётчики пересечений в ноль.
        /// </summary>
        public void Reset()
        {
            UpCount = 0;
            DownCount = 0;
        }
    }
}
