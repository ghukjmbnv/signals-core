using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    // Этот статический класс записывает разметку участков зашкалов в текстовый файл.
    public static class MarkupWriter
    {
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
