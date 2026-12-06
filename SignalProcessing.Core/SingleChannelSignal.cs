using System;

namespace SignalProcessing.Core
{
    // Этот класс хранит одномерный дискретный сигнал: частоту квантования и массив отсчётов.
    public class SingleChannelSignal
    {
        public SingleChannelSignal(float freq, float[] value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value), "Массив отсчётов сигнала не может быть null.");
            if (freq <= 0f || float.IsNaN(freq) || float.IsInfinity(freq))
                throw new ArgumentOutOfRangeException(nameof(freq), "Частота квантования должна быть положительным числом.");

            Freq = freq;
            Value = value;
        }

        public float Freq { get; }

        public float[] Value { get; }

        // Свойство формирует массив моментов времени (в секундах) для каждого отсчёта сигнала.
        public float[] TimeTick
        {
            get
            {
                float[] timeTick = new float[Value.Length];
                for (int i = 0; i < Value.Length; i++)
                {
                    timeTick[i] = i / Freq;
                }
                return timeTick;
            }
        }
    }
}
