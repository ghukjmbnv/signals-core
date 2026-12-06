using System;

namespace SignalProcessing.Core
{
    // Этот класс ограничивает значения отсчётов сигнала сверху и снизу заданными порогами.
    public class ThresholdCutter
    {
        private SingleChannelSignal _signal;

        public void SetSignal(SingleChannelSignal signal)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal), "Сигнал для обрезки не может быть null.");

            _signal = signal;
        }

        public SingleChannelSignal GetSignal()
        {
            return _signal;
        }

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
