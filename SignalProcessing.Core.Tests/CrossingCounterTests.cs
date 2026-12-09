using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет подписчик CrossingCounter в связке с ThresholdAnalyzer.
    public class CrossingCounterTests
    {
        [Fact]
        public void OnMarkerDetected_CountsUpAndDownCrossingsCorrectly()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { -1f, 1f, -1f, 1f, 2f, -2f }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            CrossingCounter counter = new CrossingCounter();
            analyzer.MarkerDetected += counter.OnMarkerDetected;

            analyzer.Analyze(signal, 0f);

            Assert.Equal(2, counter.UpCount);
            Assert.Equal(2, counter.DownCount);
            Assert.Equal(4, counter.TotalCount);
        }

        [Fact]
        public void Reset_ClearsAllCountersToZero()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { -1f, 1f, -1f }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            CrossingCounter counter = new CrossingCounter();
            analyzer.MarkerDetected += counter.OnMarkerDetected;

            analyzer.Analyze(signal, 0f);
            counter.Reset();

            Assert.Equal(0, counter.UpCount);
            Assert.Equal(0, counter.DownCount);
            Assert.Equal(0, counter.TotalCount);
        }
    }
}
