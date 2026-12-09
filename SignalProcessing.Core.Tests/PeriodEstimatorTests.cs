using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет подписчик PeriodEstimator в связке с ThresholdAnalyzer.
    public class PeriodEstimatorTests
    {
        [Fact]
        public void OnMarkerDetected_PeriodicSignal_EstimatesAveragePeriodBetweenUpCrossings()
        {
            // Пересечения вверх на индексах 1 (0.1 с), 5 (0.5 с) и 9 (0.9 с) -> средний период 0.4 с.
            float[] data = { -1f, 1f, 1f, -1f, -1f, 1f, 1f, -1f, -1f, 1f };
            SingleChannelSignal signal = new SingleChannelSignal(data, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            PeriodEstimator estimator = new PeriodEstimator();
            analyzer.MarkerDetected += estimator.OnMarkerDetected;

            analyzer.Analyze(signal, 0f);

            Assert.NotNull(estimator.EstimatedPeriod);
            Assert.Equal(0.4f, estimator.EstimatedPeriod.Value, 6);
        }

        [Fact]
        public void EstimatedPeriod_LessThanTwoUpCrossingsOrAfterReset_ReturnsNull()
        {
            SingleChannelSignal oneUp = new SingleChannelSignal(new[] { -1f, 1f, -1f }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            PeriodEstimator estimator = new PeriodEstimator();
            analyzer.MarkerDetected += estimator.OnMarkerDetected;

            analyzer.Analyze(oneUp, 0f);
            Assert.Null(estimator.EstimatedPeriod);

            SingleChannelSignal twoUps = new SingleChannelSignal(new[] { -1f, 1f, -1f, 1f }, 10f);
            estimator.Reset();
            analyzer.Analyze(twoUps, 0f);
            Assert.NotNull(estimator.EstimatedPeriod);

            estimator.Reset();
            Assert.Null(estimator.EstimatedPeriod);
        }
    }
}
