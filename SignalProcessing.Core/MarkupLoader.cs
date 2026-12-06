using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Загружает разметку участков выхода сигнала за диапазон из текстового файла.
    /// </summary>
    public static class MarkupLoader
    {
        /// <summary>
        /// Читает частоту квантования и список интервалов разметки из текстового файла.
        /// </summary>
        /// <param name="filePath">Путь к входному файлу разметки.</param>
        /// <param name="freq">Считанная частота квантования сигнала, Гц.</param>
        /// <returns>Список интервалов выхода сигнала за диапазон.</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если <paramref name="filePath"/> пуст.</exception>
        /// <exception cref="InvalidDataException">Выбрасывается при пустом файле или нарушении формата строк.</exception>
        public static List<OutOfRangeEventArgs> Load(string filePath, out float freq)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));

            using (StreamReader reader = new StreamReader(filePath))
            {
                string firstLine = reader.ReadLine();
                if (firstLine == null || !float.TryParse(firstLine.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out freq) || freq <= 0f)
                    throw new InvalidDataException("Некорректная частота в файле разметки (строка 1).");

                List<OutOfRangeEventArgs> markup = new List<OutOfRangeEventArgs>();
                int lineNumber = 1;
                while (true)
                {
                    string line = reader.ReadLine();
                    if (line == null)
                        break;

                    lineNumber++;
                    string[] bounds = line.Split(';');
                    if (bounds.Length != 2 || !int.TryParse(bounds[0], out int start) || !int.TryParse(bounds[1], out int end))
                        throw new InvalidDataException($"Некорректный формат интервала в строке {lineNumber}.");

                    markup.Add(new OutOfRangeEventArgs(start, end));
                }

                return markup;
            }
        }
    }
}
