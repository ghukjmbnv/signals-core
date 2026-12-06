using System;
using System.Collections.Generic;
using System.Linq;

namespace SignalProcessing.Core
{
    // Этот класс выполняет онлайн-фильтрацию сигнала скользящим средним с сохранением окна между вызовами.
    public class OnlineFilter
    {
        private readonly int _windowSize;
        private readonly List<float> _buffer = new List<float>();

        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize), "Размер окна должен быть положительным числом.");

            _windowSize = windowSize;
        }

        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Массив отсчётов не может быть null.");

            float[] result = new float[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                // Добавляем новый отсчёт в окно и при переполнении удаляем самый старый.
                _buffer.Add(data[i]);
                if (_buffer.Count > _windowSize)
                {
                    _buffer.RemoveAt(0);
                }

                // Вычисляем среднее значение по окну.
                result[i] = _buffer.Sum() / _windowSize;
            }

            return result;
        }
    }
}
