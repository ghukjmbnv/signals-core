using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Содержит границы участка, на котором сигнал вышел за допустимый диапазон значений.
    /// </summary>
    public class OutOfRangeEventArgs : EventArgs
    {
        /// <summary>
        /// Инициализирует аргументы события выхода сигнала за диапазон.
        /// </summary>
        /// <param name="start">Индекс первого отсчёта участка (в отсчётах, начиная с 0).</param>
        /// <param name="end">Индекс последнего отсчёта участка (в отсчётах, не меньше <paramref name="start"/>).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается при отрицательном <paramref name="start"/> или при <paramref name="end"/> меньше <paramref name="start"/>.</exception>
        public OutOfRangeEventArgs(int start, int end)
        {
            if (start < 0)
                throw new ArgumentOutOfRangeException(nameof(start), "Индекс начала участка не может быть отрицательным.");
            if (end < start)
                throw new ArgumentOutOfRangeException(nameof(end), "Индекс конца участка не может быть меньше индекса начала.");

            Start = start;
            End = end;
        }

        /// <summary>
        /// Возвращает индекс первого отсчёта участка выхода за диапазон.
        /// </summary>
        public int Start { get; }

        /// <summary>
        /// Возвращает индекс последнего отсчёта участка выхода за диапазон.
        /// </summary>
        public int End { get; }
    }
}
