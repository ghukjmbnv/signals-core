using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    // Этот статический класс записывает одномерный сигнал в текстовый файл.
    public static class SingleChannelSignalWriter
    {
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal), "Сигнал для записи не может быть null.");
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));

            // Записываем частоту в первую строку, затем каждый отсчёт на отдельной строке.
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
