using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет запись одномерного сигнала в текстовый файл.
    /// </summary>
    public static class SingleChannelSignalWriter
    {
        /// <summary>
        /// Записывает частоту квантования (в первую строку) и все отсчёты сигнала (по одному на строку) в файл.
        /// </summary>
        /// <param name="signal">Записываемый сигнал.</param>
        /// <param name="filePath">Путь к выходному текстовому файлу.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="signal"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если <paramref name="filePath"/> пуст или состоит из пробелов.</exception>
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal), "Сигнал для записи не может быть null.");
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));

            // Используем формат "R" и InvariantCulture, чтобы при обратном чтении значения совпадали точно.
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(signal.Frequency.ToString("R", CultureInfo.InvariantCulture));
                foreach (float sample in signal.Data)
                {
                    writer.WriteLine(sample.ToString("R", CultureInfo.InvariantCulture));
                }
            }
        }
    }
}
