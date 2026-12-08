using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет потоковую (онлайн) фильтрацию одномерного сигнала методом скользящего среднего
    /// с использованием циклического буфера и скользящей суммы.
    /// </summary>
    public class OnlineFilter
    {
        private readonly int _windowSize;
        private readonly CircularBuffer<float> _buffer;
        private double _runningSum;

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
            _buffer = new CircularBuffer<float>(windowSize);
            _runningSum = 0.0;
        }

        /// <summary>
        /// Фильтрует очередной фрагмент сигнала за время O(1) на один отсчёт с сохранением состояния между вызовами.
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
                float sample = data[i];

                // При поступлении первого отсчёта сигнала заполняем окно (windowSize - 1) копиями этого отсчёта.
                if (_buffer.Count == 0 && _windowSize > 1)
                {
                    for (int k = 0; k < _windowSize - 1; k++)
                    {
                        _buffer.Add(sample);
                    }
                    _runningSum = (double)(_windowSize - 1) * sample;
                }

                // Если буфер уже заполнен, вычитаем самый старый элемент перед его вытеснением.
                if (_buffer.IsFull)
                {
                    _runningSum -= _buffer[0];
                }

                _buffer.Add(sample);
                _runningSum += sample;

                result[i] = (float)(_runningSum / _windowSize);
            }

            return result;
        }

        /// <summary>
        /// Сбрасывает состояние фильтра и очищает циклический буфер, чтобы следующий вызов <see cref="Filter"/> начал новый сигнал.
        /// </summary>
        public void Reset()
        {
            _buffer.Clear();
            _runningSum = 0.0;
        }
    }
}
