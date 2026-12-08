using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет генератор меандра SquareGenerator.
    public class SquareGeneratorTests
    {
        [Fact]
        public void Generate_HalfDutyCycle_ReturnsExpectedLevels()
        {
            ISignalGenerator generator = SignalGeneratorFactory.Create(new SquareParameters
            {
                Period = 1f,
                Phase = 0f,
                Amplitude = 2f,
                DutyCycle = 0.5f
            });
            SamplingParameters sampling = new SamplingParameters(100f, 1f);

            SingleChannelSignal signal = generator.Generate(sampling);

            Assert.Equal(2f, signal.Data[0], 6);    // t = 0.00 с
            Assert.Equal(2f, signal.Data[25], 6);   // t = 0.25 с
            Assert.Equal(-2f, signal.Data[50], 6);  // t = 0.50 с
            Assert.Equal(-2f, signal.Data[75], 6);  // t = 0.75 с
        }

        [Theory]
        [InlineData(0f, 0.5f)]
        [InlineData(-1f, 0.5f)]
        [InlineData(1f, 0f)]
        [InlineData(1f, 1f)]
        public void Constructor_InvalidParameters_ThrowsArgumentOutOfRangeException(float period, float dutyCycle)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SquareGenerator(period, 0f, 1f, dutyCycle));
        }
    }
}
