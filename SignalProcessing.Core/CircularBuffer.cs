using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Циклический буфер фиксированной ёмкости, хранящий последние добавленные элементы.
    /// </summary>
    /// <typeparam name="T">Тип элементов, хранимых в буфере.</typeparam>
    public sealed class CircularBuffer<T>
    {
        /// <summary>
        /// Инициализирует пустой циклический буфер указанной ёмкости.
        /// </summary>
        /// <param name="capacity">Максимальное число элементов в буфере (положительное число).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="capacity"/> не положителен.</exception>
        public CircularBuffer(int capacity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Возвращает максимальную ёмкость буфера.
        /// </summary>
        public int Capacity => throw new NotImplementedException();

        /// <summary>
        /// Возвращает текущее число элементов в буфере.
        /// </summary>
        public int Count => throw new NotImplementedException();

        /// <summary>
        /// Показывает, заполнен ли буфер полностью.
        /// </summary>
        public bool IsFull => throw new NotImplementedException();

        /// <summary>
        /// Добавляет элемент в буфер, вытесняя самый старый при заполнении.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        public void Add(T item)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Возвращает элемент по логическому индексу (0 — самый старый, <see cref="Count"/> - 1 — самый новый).
        /// </summary>
        /// <param name="index">Логический индекс элемента.</param>
        /// <returns>Элемент буфера с указанным индексом.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс выходит за пределы [0, Count - 1].</exception>
        public T this[int index] => throw new NotImplementedException();

        /// <summary>
        /// Возвращает новый массив с копией элементов буфера от самого старого к самому новому.
        /// </summary>
        /// <returns>Массив элементов буфера.</returns>
        public T[] ToArray()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Удаляет все элементы из буфера, сохраняя его ёмкость.
        /// </summary>
        public void Clear()
        {
            throw new NotImplementedException();
        }
    }
}
