using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет генератор синусоиды SineGenerator (тесты 7 и 10).
    public class SineGeneratorTests
    {
        // Тест 7: синусоида с периодом 1 с, фазой 0 и амплитудой 1 в точках 0, 0.25 и 0.5 с даёт 0, 1 и 0.
        [Fact]
        public void Generate_StandardSine_MatchesCharacteristicPoints()
        {
            SineGenerator generator = new SineGenerator(period: 1f, phase: 0f, amplitude: 1f);
            SamplingParameters sampling = new SamplingParameters(100f, 1f);

            SingleChannelSignal signal = generator.Generate(sampling);

            Assert.Equal(0f, signal.Data[0], 6);   // t = 0.00 с
            Assert.Equal(1f, signal.Data[25], 6);  // t = 0.25 с
            Assert.Equal(0f, signal.Data[50], 6);  // t = 0.50 с
        }

        // Тест 10: конструктор синусоиды при периоде 0 выбрасывает ArgumentOutOfRangeException.
        [Fact]
        public void Constructor_ZeroPeriod_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>("period", () => new SineGenerator(0f, 0f, 1f));
        }
    }
}
