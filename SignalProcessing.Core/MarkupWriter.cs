using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Сохраняет разметку участков выхода сигнала за диапазон в текстовый файл.
    /// </summary>
    public static class MarkupWriter
    {
        /// <summary>
        /// Записывает частоту квантования и список интервалов разметки в файл.
        /// </summary>
        /// <param name="freq">Частота квантования размеченного сигнала, Гц.</param>
        /// <param name="markup">Список интервалов выхода сигнала за диапазон.</param>
        /// <param name="filePath">Путь к выходному файлу разметки.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="markup"/> равен <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если <paramref name="filePath"/> пуст.</exception>
        public static void Write(float freq, List<OutOfRangeEventArgs> markup, string filePath)
        {
            if (markup == null)
                throw new ArgumentNullException(nameof(markup), "Список разметки не может быть null.");
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(freq.ToString("R", CultureInfo.InvariantCulture));
                foreach (OutOfRangeEventArgs element in markup)
                {
                    writer.WriteLine(element.Start + ";" + element.End);
                }
            }
        }
    }
}
