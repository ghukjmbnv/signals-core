using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Анализирует массив отсчётов сигнала и уведомляет об участках выхода за заданный диапазон.
    /// </summary>
    public class SingleChannelRangeAnalyzer
    {
        private readonly float _min;
        private readonly float _max;
        private readonly int _minLength;

        /// <summary>
        /// Возникает при обнаружении участка выхода сигнала за пределы диапазона с длиной не менее минимальной.
        /// </summary>
        public event EventHandler<OutOfRangeEventArgs> OutOfRange;

        /// <summary>
        /// Создаёт анализатор диапазона значений сигнала.
        /// </summary>
        /// <param name="min">Нижняя допустимая граница значения сигнала.</param>
        /// <param name="max">Верхняя допустимая граница значения сигнала.</param>
        /// <param name="minLength">Минимальная длительность участка выхода за диапазон, в отсчётах.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="min"/> больше <paramref name="max"/> или <paramref name="minLength"/> не положителен.</exception>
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

        /// <summary>
        /// Просматривает массив отсчётов и генерирует события для всех найденных участков выхода за диапазон.
        /// </summary>
        /// <param name="data">Массив отсчётов анализируемого сигнала.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="data"/> равен <c>null</c>.</exception>
        public void Analyze(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Массив отсчётов не может быть null.");

            int start = -1;

            for (int i = 0; i < data.Length; i++)
            {
                bool outOfRange = data[i] < _min || data[i] > _max;

                if (outOfRange && start == -1)
                {
                    start = i;
                }
                else if (!outOfRange && start != -1)
                {
                    if (i - start >= _minLength)
                    {
                        OutOfRange?.Invoke(this, new OutOfRangeEventArgs(start, i - 1));
                    }
                    start = -1;
                }
            }

            if (start != -1 && data.Length - start >= _minLength)
            {
                OutOfRange?.Invoke(this, new OutOfRangeEventArgs(start, data.Length - 1));
            }
        }
    }
}
