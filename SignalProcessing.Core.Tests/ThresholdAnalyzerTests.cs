using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет анализатор пересечений ThresholdAnalyzer и событие MarkerDetected (тесты 6–11).
    public class ThresholdAnalyzerTests
    {
        // Тест 6: анализ без подписчиков находит пересечения, сохраняет ссылку на сигнал и не меняет исходный массив.
        [Fact]
        public void Analyze_WithoutSubscribers_FindsCrossingsAndKeepsSignalUnchanged()
        {
            float[] rawData = { -1f, 1f, 2f, -1f, -2f, 1f };
            float[] copy = (float[])rawData.Clone();
            SingleChannelSignal signal = new SingleChannelSignal(rawData, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();

            SignalAnalysisResult result = analyzer.Analyze(signal, 0f);

            Assert.Same(signal, result.Signal);
            Assert.Equal(3, result.Markers.Count);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[0].Direction);
            Assert.Equal(3, result.Markers[1].SampleIndex);
            Assert.Equal(CrossingDirection.Down, result.Markers[1].Direction);
            Assert.Equal(5, result.Markers[2].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[2].Direction);
            AssertSignal.Equal(copy, signal.Data, 0f);
        }

        // Тест 7: значение, равное порогу, относится к верхней области; плато не создаёт повторных маркеров.
        [Fact]
        public void Analyze_ThresholdPlateau_ReturnsTwoMarkers()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { -1f, 0f, 0f, -1f }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();

            SignalAnalysisResult result = analyzer.Analyze(signal, 0f);

            Assert.Equal(2, result.Markers.Count);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[0].Direction);
            Assert.Equal(3, result.Markers[1].SampleIndex);
            Assert.Equal(CrossingDirection.Down, result.Markers[1].Direction);
        }

        public static IEnumerable<object[]> NoCrossingSignals()
        {
            yield return new object[] { new float[0] };
            yield return new object[] { new[] { 1f } };
            yield return new object[] { new[] { 1f, 2f, 3f } };
        }

        // Тест 8: при отсутствии пересечений возвращается пустой результат и не генерируются события.
        [Theory]
        [MemberData(nameof(NoCrossingSignals))]
        public void Analyze_NoCrossings_ReturnsEmptyAndRaisesNoEvents(float[] data)
        {
            SingleChannelSignal signal = new SingleChannelSignal(data, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            int eventCount = 0;
            analyzer.MarkerDetected += (sender, e) => eventCount++;

            SignalAnalysisResult result = analyzer.Analyze(signal, 0f);

            Assert.Empty(result.Markers);
            Assert.Equal(0, eventCount);
        }

        // Тест 9: два подписчика, отписка второго и проверка sender, e.Signal и e.Marker.
        [Fact]
        public void Analyze_TwoSubscribersAndUnsubscribe_NotifiesActiveSubscribersOnly()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { -1f, 1f }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();

            int firstCount = 0;
            int secondCount = 0;
            object capturedSender = null;
            MarkerDetectedEventArgs capturedArgs = null;

            EventHandler<MarkerDetectedEventArgs> firstHandler = (sender, e) =>
            {
                firstCount++;
                capturedSender = sender;
                capturedArgs = e;
            };
            EventHandler<MarkerDetectedEventArgs> secondHandler = (sender, e) => secondCount++;

            analyzer.MarkerDetected += firstHandler;
            analyzer.MarkerDetected += secondHandler;

            SignalAnalysisResult firstResult = analyzer.Analyze(signal, 0f);

            Assert.Single(firstResult.Markers);
            Assert.Equal(1, firstCount);
            Assert.Equal(1, secondCount);
            Assert.Same(analyzer, capturedSender);
            Assert.Same(signal, capturedArgs.Signal);
            Assert.Same(firstResult.Markers[0], capturedArgs.Marker);

            analyzer.MarkerDetected -= secondHandler;

            SignalAnalysisResult secondResult = analyzer.Analyze(signal, 0f);

            Assert.Single(secondResult.Markers);
            Assert.Equal(2, firstCount);
            Assert.Equal(1, secondCount);
            Assert.Same(secondResult.Markers[0], capturedArgs.Marker);
        }

        // Тест 10 (часть 1): signal == null вызывает ArgumentNullException без генерации событий.
        [Fact]
        public void Analyze_NullSignal_ThrowsArgumentNullExceptionWithoutEvents()
        {
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            int eventCount = 0;
            analyzer.MarkerDetected += (sender, e) => eventCount++;

            Assert.Throws<ArgumentNullException>("signal", () => analyzer.Analyze(null, 0f));
            Assert.Equal(0, eventCount);
        }

        // Тест 10 (часть 2): порог NaN или бесконечность вызывает ArgumentOutOfRangeException без генерации событий.
        [Theory]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        [InlineData(float.NegativeInfinity)]
        public void Analyze_NonFiniteThreshold_ThrowsArgumentOutOfRangeExceptionWithoutEvents(float threshold)
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { -1f, 1f }, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            int eventCount = 0;
            analyzer.MarkerDetected += (sender, e) => eventCount++;

            Assert.Throws<ArgumentOutOfRangeException>("threshold", () => analyzer.Analyze(signal, threshold));
            Assert.Equal(0, eventCount);
        }

        public static IEnumerable<object[]> InvalidSampleSignals()
        {
            yield return new object[] { new[] { -1f, 1f, float.NaN } };
            yield return new object[] { new[] { -1f, 1f, float.PositiveInfinity } };
            yield return new object[] { new[] { -1f, 1f, float.NegativeInfinity } };
        }

        // Тест 11: NaN или бесконечность среди отсчётов (даже после пары пересечения) вызывает именно ArgumentException с ParamName = signal и ноль событий.
        [Theory]
        [MemberData(nameof(InvalidSampleSignals))]
        public void Analyze_NonFiniteSamples_ThrowsArgumentExceptionWithoutEvents(float[] data)
        {
            SingleChannelSignal signal = new SingleChannelSignal(data, 10f);
            ThresholdAnalyzer analyzer = new ThresholdAnalyzer();
            int eventCount = 0;
            analyzer.MarkerDetected += (sender, e) => eventCount++;

            Assert.Throws<ArgumentException>("signal", () => analyzer.Analyze(signal, 0f));
            Assert.Equal(0, eventCount);
        }
    }
}
