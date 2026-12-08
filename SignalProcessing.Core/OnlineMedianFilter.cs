using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Выполняет потоковую (онлайн) медианную фильтрацию сигнала с хранением окна в циклическом буфере.
    /// </summary>
    public class OnlineMedianFilter
    {
        private readonly int _windowSize;
        private readonly CircularBuffer<float> _buffer;

        /// <summary>
        /// Инициализирует онлайн медианный фильтр с заданным нечётным размером окна.
        /// </summary>
        /// <param name="windowSize">Размер окна фильтрации в отсчётах (положительное нечётное число).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="windowSize"/> не положителен или чётен.</exception>
        public OnlineMedianFilter(int windowSize)
        {
            if (windowSize <= 0 || windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize), "Размер окна медианного фильтра должен быть положительным нечётным числом.");

            _windowSize = windowSize;
            _buffer = new CircularBuffer<float>(windowSize);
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
            int middleIndex = _windowSize / 2;

            for (int i = 0; i < data.Length; i++)
            {
                float sample = data[i];

                // В начале сигнала заполняем буфер (windowSize - 1) копиями первого отсчёта.
                if (_buffer.Count == 0 && _windowSize > 1)
                {
                    for (int k = 0; k < _windowSize - 1; k++)
                    {
                        _buffer.Add(sample);
                    }
                }

                _buffer.Add(sample);

                // Сортируем копию окна, не изменяя порядок элементов внутри циклического буфера.
                float[] copy = _buffer.ToArray();
                Array.Sort(copy);
                result[i] = copy[middleIndex];
            }

            return result;
        }

        /// <summary>
        /// Сбрасывает состояние фильтра и очищает циклический буфер для обработки нового сигнала.
        /// </summary>
        public void Reset()
        {
            _buffer.Clear();
        }
    }
}
