using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет чтение одномерного сигнала из текстового файла.
    /// </summary>
    public static class SingleChannelSignalReader
    {
        /// <summary>
        /// Читает сигнал из текстового файла: первая строка содержит частоту квантования (Гц), последующие — значения отсчётов.
        /// </summary>
        /// <param name="filePath">Путь к входному текстовому файлу.</param>
        /// <returns>Загруженный экземпляр <see cref="SingleChannelSignal"/>.</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если <paramref name="filePath"/> пуст или состоит из пробелов.</exception>
        /// <exception cref="InvalidDataException">Выбрасывается, если файл пуст, содержит нечисловую строку или неположительную частоту.</exception>
        public static SingleChannelSignal Read(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));

            using (StreamReader reader = new StreamReader(filePath))
            {
                string firstLine = reader.ReadLine();
                if (firstLine == null)
                    throw new InvalidDataException("Файл пуст (строка 1).");

                if (!TryParseFloat(firstLine, out float frequency) || frequency <= 0f || float.IsNaN(frequency) || float.IsInfinity(frequency))
                    throw new InvalidDataException("Некорректная частота квантования в строке 1.");

                List<float> values = new List<float>();
                int lineNumber = 1;

                while (true)
                {
                    string line = reader.ReadLine();
                    if (line == null)
                        break;

                    lineNumber++;
                    if (!TryParseFloat(line, out float sample) || float.IsNaN(sample) || float.IsInfinity(sample))
                        throw new InvalidDataException($"Некорректное числовое значение в строке {lineNumber}.");

                    values.Add(sample);
                }

                return new SingleChannelSignal(values.ToArray(), frequency);
            }
        }

        // Метод пытается разобрать число сначала в инвариантной локали (с точкой), затем в текущей локали.
        private static bool TryParseFloat(string text, out float value)
        {
            string trimmed = text.Trim();
            if (float.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return true;
            return float.TryParse(trimmed, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
        }
    }
}
