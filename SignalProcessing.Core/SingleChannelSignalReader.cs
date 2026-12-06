using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    // Этот статический класс загружает одномерный сигнал из текстового файла.
    public static class SingleChannelSignalReader
    {
        public static SingleChannelSignal Read(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));

            using (StreamReader reader = new StreamReader(filePath))
            {
                string firstLine = reader.ReadLine();
                if (firstLine == null)
                    throw new InvalidDataException("Файл пуст (строка 1).");

                if (!TryParseFloat(firstLine, out float freq) || freq <= 0f || float.IsNaN(freq) || float.IsInfinity(freq))
                    throw new InvalidDataException("Некорректное значение частоты квантования в строке 1.");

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

                return new SingleChannelSignal(freq, values.ToArray());
            }
        }

        // Вспомогательный метод разбирает число с точкой или запятой.
        private static bool TryParseFloat(string text, out float value)
        {
            string trimmed = text.Trim();
            if (float.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return true;
            return float.TryParse(trimmed, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
        }
    }
}
