using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет пороговое ограничение значений одномерного сигнала сверху и снизу.
    /// </summary>
    public class ThresholdCutter
    {
        private SingleChannelSignal _signal;

        /// <summary>
        /// Задаёт сигнал, над которым будут выполняться операции пороговой обрезки.
        /// </summary>
        /// <param name="signal">Исходный одномерный сигнал.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="signal"/> равен <c>null</c>.</exception>
        public void SetSignal(SingleChannelSignal signal)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal), "Сигнал для обрезки не может быть null.");

            _signal = signal;
        }

        /// <summary>
        /// Возвращает текущий установленный сигнал.
        /// </summary>
        /// <returns>Экземпляр <see cref="SingleChannelSignal"/> или <c>null</c>, если сигнал не установлен.</returns>
        public SingleChannelSignal GetSignal()
        {
            return _signal;
        }

        /// <summary>
        /// Ограничивает все отсчёты сигнала сверху заданным порогом.
        /// </summary>
        /// <param name="upThr">Верхний порог ограничения значения сигнала.</param>
        /// <exception cref="InvalidOperationException">Выбрасывается, если сигнал не был установлен.</exception>
        public void CutUp(float upThr)
        {
            EnsureSignalSet();
            for (int i = 0; i < _signal.Value.Length; i++)
            {
                if (_signal.Value[i] > upThr)
                {
                    _signal.Value[i] = upThr;
                }
            }
        }

        /// <summary>
        /// Ограничивает все отсчёты сигнала снизу заданным порогом.
        /// </summary>
        /// <param name="downThr">Нижний порог ограничения значения сигнала.</param>
        /// <exception cref="InvalidOperationException">Выбрасывается, если сигнал не был установлен.</exception>
        public void CutDown(float downThr)
        {
            EnsureSignalSet();
            for (int i = 0; i < _signal.Value.Length; i++)
            {
                if (_signal.Value[i] < downThr)
                {
                    _signal.Value[i] = downThr;
                }
            }
        }

        /// <summary>
        /// Одновременно ограничивает отсчёты сигнала сверху и снизу.
        /// </summary>
        /// <param name="upThr">Верхний порог ограничения значения сигнала.</param>
        /// <param name="downThr">Нижний порог ограничения значения сигнала.</param>
        /// <exception cref="InvalidOperationException">Выбрасывается, если сигнал не был установлен.</exception>
        public void CutUpAndDown(float upThr, float downThr)
        {
            EnsureSignalSet();
            for (int i = 0; i < _signal.Value.Length; i++)
            {
                if (_signal.Value[i] > upThr)
                {
                    _signal.Value[i] = upThr;
                }
                else if (_signal.Value[i] < downThr)
                {
                    _signal.Value[i] = downThr;
                }
            }
        }

        private void EnsureSignalSet()
        {
            if (_signal == null)
                throw new InvalidOperationException("Перед выполнением обрезки необходимо задать сигнал через SetSignal.");
        }
    }
}
