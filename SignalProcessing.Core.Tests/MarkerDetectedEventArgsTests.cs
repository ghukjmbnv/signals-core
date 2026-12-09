using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет вычисление времени и значения в MarkerDetectedEventArgs (тест 5).
    public class MarkerDetectedEventArgsTests
    {
        // Тест 5: для сигнала {0, 2, -3} с частотой 10 Гц и маркера (2, Down) Time = 0.2 с, Value = -3.
        [Fact]
        public void Constructor_ValidSignalAndMarker_ComputesTimeAndValue()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { 0f, 2f, -3f }, 10f);
            SignalMarker marker = new SignalMarker(2, CrossingDirection.Down);

            MarkerDetectedEventArgs args = new MarkerDetectedEventArgs(signal, marker);

            Assert.Same(signal, args.Signal);
            Assert.Same(marker, args.Marker);
            Assert.Equal(0.2f, args.Time, 6);
            Assert.Equal(-3f, args.Value, 6);
        }
    }
}
