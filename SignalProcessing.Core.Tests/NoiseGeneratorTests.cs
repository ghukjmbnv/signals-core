using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет генератор белого шума NoiseGenerator (тест 9).
    public class NoiseGeneratorTests
    {
        // Тест 9: значения лежат в [-R, R], а два вызова с одним seed дают одинаковый результат.
        [Fact]
        public void Generate_FixedSeed_WithinRangeAndReproducible()
        {
            const float range = 2.5f;
            NoiseGenerator generator = new NoiseGenerator(range, () => new Random(42));
            SamplingParameters sampling = new SamplingParameters(100f, 2f);

            SingleChannelSignal first = generator.Generate(sampling);
            SingleChannelSignal second = generator.Generate(sampling);

            foreach (float value in first.Data)
            {
                Assert.InRange(value, -range, range);
            }

            AssertSignal.Equal(first.Data, second.Data, 1e-6f);
        }
    }
}
