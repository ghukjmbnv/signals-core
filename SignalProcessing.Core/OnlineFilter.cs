using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет потоковую (онлайн) фильтрацию одномерного сигнала методом скользящего среднего.
    /// </summary>
    public class OnlineFilter
    {
        private readonly int _windowSize;
        private readonly List<float> _buffer = new List<float>();

        /// <summary>
        /// Инициализирует онлайн-фильтр с заданным размером окна.
        /// </summary>
        /// <param name="windowSize">Размер окна фильтрации в отсчётах (положительное число).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="windowSize"/> не положителен.</exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize), "Размер окна должен быть положительным числом.");

            _windowSize = windowSize;
        }

        /// <summary>
        /// Фильтрует очередной фрагмент сигнала с сохранением состояния окна между вызовами.
        /// </summary>
        /// <param name="data">Массив очередных отсчётов сигнала.</param>
        /// <returns>Новый массив отфильтрованных отсчётов той же длины.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="data"/> равен <c>null</c>.</exception>
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Массив отсчётов не может быть null.");
            if (data.Length == 0)
                return new float[0];

            float[] result = new float[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                // При поступлении самого первого отсчёта x0 заполняем окно (windowSize - 1) копиями x0.
                if (_buffer.Count == 0)
                {
                    for (int k = 0; k < _windowSize - 1; k++)
                    {
                        _buffer.Add(data[i]);
                    }
                }

                _buffer.Add(data[i]);
                if (_buffer.Count > _windowSize)
                {
                    _buffer.RemoveAt(0);
                }

                double sum = 0.0;
                for (int j = 0; j < _buffer.Count; j++)
                {
                    sum += _buffer[j];
                }

                result[i] = (float)(sum / _windowSize);
            }

            return result;
        }

        /// <summary>
        /// Сбрасывает накопленное состояние фильтра, чтобы следующий вызов <see cref="Filter"/> начал обработку нового сигнала.
        /// </summary>
        public void Reset()
        {
            _buffer.Clear();
        }
    }
}
