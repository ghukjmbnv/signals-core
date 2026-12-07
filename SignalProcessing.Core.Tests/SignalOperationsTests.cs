using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет операции Sum и Concat класса SignalOperations (тесты 18–22).
    public class SignalOperationsTests
    {
        // Тест 18: суммирование сигналов разной длины дополняет короткий нулями.
        [Fact]
        public void Sum_DifferentLengths_PadsShorterWithZeros()
        {
            SingleChannelSignal s1 = new SingleChannelSignal(new[] { 1f, 2f, 3f }, 100f);
            SingleChannelSignal s2 = new SingleChannelSignal(new[] { 10f, 20f }, 100f);

            SingleChannelSignal result = SignalOperations.Sum(new[] { s1, s2 });

            Assert.Equal(100f, result.Frequency, 5);
            AssertSignal.Equal(new[] { 11f, 22f, 3f }, result.Data, 1e-5f);
        }

        // Тест 19: последовательная склейка объединяет отсчёты в порядке следования.
        [Fact]
        public void Concat_TwoSignals_ReturnsSequentialSamples()
        {
            SingleChannelSignal s1 = new SingleChannelSignal(new[] { 1f, 2f }, 100f);
            SingleChannelSignal s2 = new SingleChannelSignal(new[] { 3f }, 100f);

            SingleChannelSignal result = SignalOperations.Concat(new[] { s1, s2 });

            Assert.Equal(100f, result.Frequency, 5);
            AssertSignal.Equal(new[] { 1f, 2f, 3f }, result.Data, 1e-5f);
        }

        // Тест 20 (часть 1): Sum выбрасывает ArgumentException при разных частотах.
        [Fact]
        public void Sum_DifferentFrequencies_ThrowsArgumentException()
        {
            SingleChannelSignal s1 = new SingleChannelSignal(new[] { 1f, 2f }, 100f);
            SingleChannelSignal s2 = new SingleChannelSignal(new[] { 3f, 4f }, 200f);

            Assert.Throws<ArgumentException>(() => SignalOperations.Sum(new[] { s1, s2 }));
        }

        // Тест 20 (часть 2): Concat выбрасывает ArgumentException при разных частотах.
        [Fact]
        public void Concat_DifferentFrequencies_ThrowsArgumentException()
        {
            SingleChannelSignal s1 = new SingleChannelSignal(new[] { 1f, 2f }, 100f);
            SingleChannelSignal s2 = new SingleChannelSignal(new[] { 3f, 4f }, 200f);

            Assert.Throws<ArgumentException>(() => SignalOperations.Concat(new[] { s1, s2 }));
        }

        // Тест 21 (Д, часть 1): пустой список вызывает ArgumentException.
        [Fact]
        public void Operations_EmptyList_ThrowsArgumentException()
        {
            IReadOnlyList<SingleChannelSignal> empty = new List<SingleChannelSignal>();

            Assert.Throws<ArgumentException>(() => SignalOperations.Sum(empty));
            Assert.Throws<ArgumentException>(() => SignalOperations.Concat(empty));
        }

        // Тест 21 (Д, часть 2): null вместо списка вызывает ArgumentNullException.
        [Fact]
        public void Operations_NullList_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => SignalOperations.Sum(null));
            Assert.Throws<ArgumentNullException>(() => SignalOperations.Concat(null));
        }

        // Тест 21 (Д, часть 3): список, содержащий null-элемент, вызывает ArgumentNullException.
        [Fact]
        public void Operations_ListContainingNull_ThrowsArgumentNullException()
        {
            SingleChannelSignal[] withNull = { new SingleChannelSignal(new[] { 1f }, 100f), null };

            Assert.Throws<ArgumentNullException>(() => SignalOperations.Sum(withNull));
            Assert.Throws<ArgumentNullException>(() => SignalOperations.Concat(withNull));
        }

        // Тест 22 (Д): исходные сигналы не изменяются после вызова Sum.
        [Fact]
        public void Sum_ValidSignals_DoesNotModifyInputs()
        {
            SingleChannelSignal s1 = new SingleChannelSignal(new[] { 1f, 2f, 3f }, 100f);
            SingleChannelSignal s2 = new SingleChannelSignal(new[] { 4f, 5f }, 100f);

            SignalOperations.Sum(new[] { s1, s2 });

            AssertSignal.Equal(new[] { 1f, 2f, 3f }, s1.Data, 0f);
            AssertSignal.Equal(new[] { 4f, 5f }, s2.Data, 0f);
        }
    }
}
