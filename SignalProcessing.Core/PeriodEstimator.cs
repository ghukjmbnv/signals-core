using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Подписчик на событие <see cref="ThresholdAnalyzer.MarkerDetected"/>, оценивающий средний период сигнала
    /// по интервалам между последовательными пересечениями порога вверх.
    /// </summary>
    public sealed class PeriodEstimator
    {
        private float? _lastUpTime;
        private double _intervalsSum;
        private int _intervalsCount;

        /// <summary>
        /// Возвращает оценку среднего периода сигнала в секундах либо <c>null</c>, если найдено менее двух пересечений вверх.
        /// </summary>
        public float? EstimatedPeriod
        {
            get
            {
                if (_intervalsCount == 0)
                    return null;
                return (float)(_intervalsSum / _intervalsCount);
            }
        }

        /// <summary>
        /// Обрабатывает событие обнаружения очередного маркера и обновляет оценку периода при пересечении вверх.
        /// </summary>
        /// <param name="sender">Источник события (анализатор).</param>
        /// <param name="e">Данные обнаруженного маркера.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="e"/> равен <c>null</c>.</exception>
        public void OnMarkerDetected(object sender, MarkerDetectedEventArgs e)
        {
            if (e == null)
                throw new ArgumentNullException(nameof(e), "Данные события маркера не могут быть null.");

            if (e.Marker.Direction != CrossingDirection.Up)
                return;

            if (_lastUpTime.HasValue)
            {
                _intervalsSum += (double)e.Time - _lastUpTime.Value;
                _intervalsCount++;
            }

            _lastUpTime = e.Time;
        }

        /// <summary>
        /// Сбрасывает накопленные данные оценки периода.
        /// </summary>
        public void Reset()
        {
            _lastUpTime = null;
            _intervalsSum = 0.0;
            _intervalsCount = 0;
        }
    }
}
