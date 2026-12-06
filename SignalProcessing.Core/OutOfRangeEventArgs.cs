using System;

namespace SignalProcessing.Core
{
    // Этот класс хранит данные события выхода сигнала за допустимый диапазон (индексы начала и конца участка).
    public class OutOfRangeEventArgs : EventArgs
    {
        public OutOfRangeEventArgs(int start, int end)
        {
            if (start < 0)
                throw new ArgumentOutOfRangeException(nameof(start), "Индекс начала участка не может быть отрицательным.");
            if (end < start)
                throw new ArgumentOutOfRangeException(nameof(end), "Индекс конца участка не может быть меньше индекса начала.");

            Start = start;
            End = end;
        }

        public int Start { get; }

        public int End { get; }
    }
}
