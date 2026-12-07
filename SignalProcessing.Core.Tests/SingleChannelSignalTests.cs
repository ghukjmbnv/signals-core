using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет валидацию аргументов конструктора SingleChannelSignal (тесты 1–2).
    public class SingleChannelSignalTests
    {
        [Fact]
        public void Constructor_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("data", () => new SingleChannelSignal(null, 100f));
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Constructor_NonPositiveFrequency_ThrowsArgumentOutOfRangeException(float frequency)
        {
            float[] data = { 1f, 2f, 3f };

            Assert.Throws<ArgumentOutOfRangeException>("frequency", () => new SingleChannelSignal(data, frequency));
        }
    }
}
