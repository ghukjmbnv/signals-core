using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет генератор линейного сигнала LineGenerator (тест 8).
    public class LineGeneratorTests
    {
        // Тест 8: прямая y = 2t + 1 совпадает с аналитической формулой во всех отсчётах.
        [Fact]
        public void Generate_Line2tPlus1_MatchesFormulaAtAllPoints()
        {
            LineGenerator generator = new LineGenerator(k: 2f, b: 1f);
            SamplingParameters sampling = new SamplingParameters(10f, 2f);

            SingleChannelSignal signal = generator.Generate(sampling);

            float[] expected = new float[sampling.SampleCount];
            for (int i = 0; i < expected.Length; i++)
            {
                expected[i] = 2f * sampling.TimeAt(i) + 1f;
            }

            AssertSignal.Equal(expected, signal.Data, 1e-6f);
        }
    }
}
