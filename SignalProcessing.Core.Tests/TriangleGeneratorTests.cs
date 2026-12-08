using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет генератор треугольного сигнала TriangleGenerator.
    public class TriangleGeneratorTests
    {
        [Fact]
        public void Generate_UnitTriangle_MatchesCharacteristicPoints()
        {
            ISignalGenerator generator = SignalGeneratorFactory.Create(new TriangleParameters
            {
                Period = 1f,
                Phase = 0f,
                Amplitude = 1f
            });
            SamplingParameters sampling = new SamplingParameters(100f, 1f);

            SingleChannelSignal signal = generator.Generate(sampling);

            Assert.Equal(-1f, signal.Data[0], 6);  // t = 0.00 с
            Assert.Equal(0f, signal.Data[25], 6);  // t = 0.25 с
            Assert.Equal(1f, signal.Data[50], 6);  // t = 0.50 с
            Assert.Equal(0f, signal.Data[75], 6);  // t = 0.75 с
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-0.5f)]
        public void Constructor_NonPositivePeriod_ThrowsArgumentOutOfRangeException(float period)
        {
            Assert.Throws<ArgumentOutOfRangeException>("period", () => new TriangleGenerator(period, 0f, 1f));
        }
    }
}
