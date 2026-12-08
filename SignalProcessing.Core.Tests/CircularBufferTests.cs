using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет поведение циклического буфера CircularBuffer<T> (тесты 23–30 и примеры из задания).
    public class CircularBufferTests
    {
        [Fact]
        public void Add_BeyondCapacity_OldestElementsAreDropped()
        {
            var buffer = new CircularBuffer<int>(3);

            for (int i = 1; i <= 5; i++)
                buffer.Add(i);

            Assert.Equal(3, buffer.Count);
            Assert.Equal(new[] { 3, 4, 5 }, buffer.ToArray());
            Assert.Equal(3, buffer[0]);
            Assert.Equal(5, buffer[2]);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(2)]
        public void Indexer_OutOfRange_Throws(int index)
        {
            var buffer = new CircularBuffer<int>(5);
            buffer.Add(10);
            buffer.Add(20);

            Assert.Throws<ArgumentOutOfRangeException>(() => buffer[index]);
        }

        // Тест 23: новый буфер ёмкости 4 пуст и возвращает пустой массив.
        [Fact]
        public void Constructor_NewBuffer_HasExpectedInitialState()
        {
            var buffer = new CircularBuffer<int>(4);

            Assert.Equal(4, buffer.Capacity);
            Assert.Equal(0, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Empty(buffer.ToArray());
        }

        // Тест 24: добавление двух элементов в буфер ёмкости 4 сохраняет их порядок.
        [Fact]
        public void Add_TwoElementsInCapacityFour_PreservesOrder()
        {
            var buffer = new CircularBuffer<int>(4);

            buffer.Add(10);
            buffer.Add(20);

            Assert.Equal(2, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Equal(new[] { 10, 20 }, buffer.ToArray());
        }

        // Тест 25: после добавления ровно Capacity элементов IsFull становится true.
        [Fact]
        public void Add_ExactlyCapacityElements_SetsIsFullTrue()
        {
            var buffer = new CircularBuffer<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            Assert.Equal(3, buffer.Count);
            Assert.True(buffer.IsFull);
        }

        // Тест 26: буфер ёмкости 1 хранит только последний добавленный элемент.
        [Fact]
        public void Add_CapacityOne_KeepsOnlyLastElement()
        {
            var buffer = new CircularBuffer<int>(1);

            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);

            Assert.Equal(1, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(30, buffer[0]);
            Assert.Equal(new[] { 30 }, buffer.ToArray());
        }

        // Тест 27: буфер ёмкости 7 после 1000 добавлений хранит числа 994..1000.
        [Fact]
        public void Add_ThousandElementsInCapacitySeven_KeepsLastSeven()
        {
            var buffer = new CircularBuffer<int>(7);

            for (int i = 1; i <= 1000; i++)
                buffer.Add(i);

            Assert.Equal(new[] { 994, 995, 996, 997, 998, 999, 1000 }, buffer.ToArray());
        }

        // Тест 28: Clear после переполнения позволяет корректно добавлять новые элементы с нуля.
        [Fact]
        public void Clear_AfterOverflow_ResetsStateCorrectly()
        {
            var buffer = new CircularBuffer<int>(3);
            for (int i = 1; i <= 5; i++)
                buffer.Add(i);

            buffer.Clear();
            buffer.Add(99);

            Assert.Equal(3, buffer.Capacity);
            Assert.Equal(1, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Equal(99, buffer[0]);
        }

        // Тест 29: некорректная ёмкость 0 или -1 вызывает ArgumentOutOfRangeException.
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_NonPositiveCapacity_ThrowsArgumentOutOfRangeException(int capacity)
        {
            Assert.Throws<ArgumentOutOfRangeException>("capacity", () => new CircularBuffer<int>(capacity));
        }

        // Тест 30 (Д): изменение массива, возвращённого ToArray(), не влияет на содержимое буфера.
        [Fact]
        public void ToArray_ModifyingReturnedArray_DoesNotAffectBuffer()
        {
            var buffer = new CircularBuffer<int>(3);
            buffer.Add(1);
            buffer.Add(2);

            int[] snapshot = buffer.ToArray();
            snapshot[0] = 777;

            Assert.Equal(1, buffer[0]);
            Assert.Equal(new[] { 1, 2 }, buffer.ToArray());
        }
    }
}
