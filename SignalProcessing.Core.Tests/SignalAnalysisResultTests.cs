using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет результат анализа SignalAnalysisResult (тесты 3–4).
    public class SignalAnalysisResultTests
    {
        // Тест 3: проверка исключений при null и выходе индекса маркера за пределы длины сигнала.
        [Fact]
        public void Constructor_InvalidArguments_ThrowsExpectedExceptions()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { 1f, 2f }, 10f);
            SignalMarker[] validMarkers = { new SignalMarker(1, CrossingDirection.Up) };
            SignalMarker[] outOfRangeMarkers = { new SignalMarker(2, CrossingDirection.Up) };

            Assert.Throws<ArgumentNullException>("signal", () => new SignalAnalysisResult(null, validMarkers));
            Assert.Throws<ArgumentNullException>("markers", () => new SignalAnalysisResult(signal, null));
            Assert.Throws<ArgumentOutOfRangeException>("markers", () => new SignalAnalysisResult(signal, outOfRangeMarkers));
        }

        // Тест 4: изменение исходного списка после создания результата не влияет на Markers; Markers не является List<SignalMarker>.
        [Fact]
        public void Constructor_CopiesMarkers_ResultIsImmutable()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { 0f, 1f, 2f, 3f }, 10f);
            List<SignalMarker> source = new List<SignalMarker>
            {
                new SignalMarker(1, CrossingDirection.Up)
            };

            SignalAnalysisResult result = new SignalAnalysisResult(signal, source);
            source.Add(new SignalMarker(2, CrossingDirection.Down));

            Assert.Single(result.Markers);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.False(result.Markers is List<SignalMarker>);
        }
    }
}
