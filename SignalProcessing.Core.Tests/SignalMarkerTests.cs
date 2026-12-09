using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет модель маркера SignalMarker (тесты 1–2).
    public class SignalMarkerTests
    {
        // Тест 1: корректные параметры сохраняются в свойствах маркера.
        [Fact]
        public void Constructor_ValidArguments_SetsProperties()
        {
            SignalMarker marker = new SignalMarker(3, CrossingDirection.Up);

            Assert.Equal(3, marker.SampleIndex);
            Assert.Equal(CrossingDirection.Up, marker.Direction);
        }

        // Тест 2 (часть 1): отрицательный индекс вызывает ArgumentOutOfRangeException с ParamName = sampleIndex.
        [Fact]
        public void Constructor_NegativeIndex_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                "sampleIndex",
                () => new SignalMarker(-1, CrossingDirection.Up));
        }

        // Тест 2 (часть 2): недопустимое значение перечисления вызывает ArgumentOutOfRangeException с ParamName = direction.
        [Fact]
        public void Constructor_InvalidDirection_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                "direction",
                () => new SignalMarker(0, (CrossingDirection)42));
        }
    }
}
