using System;

namespace SignalProcessing.Core
{
    // Этот класс ищет непрерывные участки выхода сигнала за пределы заданного диапазона [min, max].
    public class SingleChannelRangeAnalyzer
    {
        private readonly float _min;
        private readonly float _max;
        private readonly int _minLength;

        public event EventHandler<OutOfRangeEventArgs> OutOfRange;

        public SingleChannelRangeAnalyzer(float min, float max, int minLength)
        {
            if (min > max)
                throw new ArgumentOutOfRangeException(nameof(min), "Нижняя граница диапазона не может превышать верхнюю.");
            if (minLength <= 0)
                throw new ArgumentOutOfRangeException(nameof(minLength), "Минимальная длина участка должна быть положительной.");

            _min = min;
            _max = max;
            _minLength = minLength;
        }

        public void Analyze(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Массив отсчётов не может быть null.");

            int start = -1;

            for (int i = 0; i < data.Length; i++)
            {
                bool outOfRange = data[i] < _min || data[i] > _max;

                // Фиксируем начало нового участка выхода за диапазон.
                if (outOfRange && start == -1)
                {
                    start = i;
                }
                // Завершаем участок и проверяем, достаточно ли он длинный.
                else if (!outOfRange && start != -1)
                {
                    if (i - start >= _minLength)
                    {
                        OutOfRange?.Invoke(this, new OutOfRangeEventArgs(start, i - 1));
                    }
                    start = -1;
                }
            }

            // Обрабатываем случай, когда выход за диапазон продолжался до конца массива.
            if (start != -1 && data.Length - start >= _minLength)
            {
                OutOfRange?.Invoke(this, new OutOfRangeEventArgs(start, data.Length - 1));
            }
        }
    }
}
