using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет параметры дискретизации SamplingParameters (тесты 1–2).
    public class SamplingParametersTests
    {
        // Тест 1: при частоте 100 Гц и длительности 2 с число отсчётов равно 200.
        [Fact]
        public void Constructor_100HzAnd2Seconds_SampleCountIs200()
        {
            SamplingParameters sampling = new SamplingParameters(100f, 2f);

            Assert.Equal(200, sampling.SampleCount);
            Assert.Equal(0f, sampling.TimeAt(0), 6);
            Assert.Equal(0.5f, sampling.TimeAt(50), 6);
        }

        // Тест 2: нулевая или отрицательная частота вызывает ArgumentOutOfRangeException.
        [Theory]
        [InlineData(0f)]
        [InlineData(-10f)]
        public void Constructor_NonPositiveSamplingRate_ThrowsArgumentOutOfRangeException(float rate)
        {
            Assert.Throws<ArgumentOutOfRangeException>("samplingRate", () => new SamplingParameters(rate, 2f));
        }
    }
}
