using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Циклический буфер фиксированной ёмкости на основе массива, обеспечивающий добавление и индексирование за время O(1).
    /// </summary>
    /// <typeparam name="T">Тип элементов, хранимых в буфере.</typeparam>
    public sealed class CircularBuffer<T>
    {
        private readonly T[] _items;
        private int _start;
        private int _count;

        /// <summary>
        /// Инициализирует пустой циклический буфер указанной ёмкости.
        /// </summary>
        /// <param name="capacity">Максимальное число элементов в буфере (положительное число).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="capacity"/> не положителен.</exception>
        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость буфера должна быть положительным числом.");

            _items = new T[capacity];
            _start = 0;
            _count = 0;
        }

        /// <summary>
        /// Возвращает максимальную ёмкость буфера.
        /// </summary>
        public int Capacity
        {
            get { return _items.Length; }
        }

        /// <summary>
        /// Возвращает текущее число элементов в буфере.
        /// </summary>
        public int Count
        {
            get { return _count; }
        }

        /// <summary>
        /// Показывает, заполнен ли буфер полностью (<see cref="Count"/> == <see cref="Capacity"/>).
        /// </summary>
        public bool IsFull
        {
            get { return _count == _items.Length; }
        }

        /// <summary>
        /// Добавляет элемент в буфер за постоянное время O(1); при переполнении вытесняет самый старый элемент.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        public void Add(T item)
        {
            if (_count < _items.Length)
            {
                // Пока буфер не заполнен, записываем новый элемент в следующую свободную ячейку.
                int writeIndex = (_start + _count) % _items.Length;
                _items[writeIndex] = item;
                _count++;
            }
            else
            {
                // Когда буфер полон, перезаписываем самый старый элемент и сдвигаем указатель начала по кольцу.
                _items[_start] = item;
                _start = (_start + 1) % _items.Length;
            }
        }

        /// <summary>
        /// Возвращает элемент по логическому индексу (0 — самый старый, <see cref="Count"/> - 1 — самый новый).
        /// </summary>
        /// <param name="index">Логический индекс элемента.</param>
        /// <returns>Элемент буфера с указанным индексом.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="index"/> меньше 0 или не меньше <see cref="Count"/>.</exception>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index), "Индекс выходит за границы текущего числа элементов буфера.");

                return _items[(_start + index) % _items.Length];
            }
        }

        /// <summary>
        /// Возвращает новый массив с копией содержимого буфера от самого старого элемента к самому новому.
        /// </summary>
        /// <returns>Копия элементов буфера.</returns>
        public T[] ToArray()
        {
            T[] copy = new T[_count];
            for (int i = 0; i < _count; i++)
            {
                copy[i] = _items[(_start + i) % _items.Length];
            }
            return copy;
        }

        /// <summary>
        /// Очищает буфер, сбрасывая счётчик элементов и указатель начала, но сохраняя его ёмкость.
        /// </summary>
        public void Clear()
        {
            Array.Clear(_items, 0, _items.Length);
            _start = 0;
            _count = 0;
        }
    }
}
