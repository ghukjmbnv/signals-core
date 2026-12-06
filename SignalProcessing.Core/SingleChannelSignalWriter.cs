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
        /// Сохраняет частоту квантования и отсчёты сигнала в текстовый файл.
        /// </summary>
        /// <param name="signal">Сигнал, который необходимо записать в файл.</param>
        /// <param name="filePath">Путь к выходному файлу.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="signal"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если <paramref name="filePath"/> пуст или состоит из пробелов.</exception>
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal), "Сигнал для записи не может быть null.");
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));

            // Используем InvariantCulture, чтобы точка всегда служила десятичным разделителем.
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(signal.Freq.ToString("R", CultureInfo.InvariantCulture));
                foreach (float element in signal.Value)
                {
                    writer.WriteLine(element.ToString("R", CultureInfo.InvariantCulture));
                }
            }
        }
    }
}
