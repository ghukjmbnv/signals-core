using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет работу OfflineFilter (тесты 3–9).
    public class OfflineFilterTests
    {
        // Тест 3: константный сигнал не изменяется после фильтрации.
        [Fact]
        public void Filter_ConstantSignal_ReturnsSameConstant()
        {
            float[] data = { 5f, 5f, 5f, 5f, 5f };

            float[] result = OfflineFilter.Filter(data, 3);

            AssertSignal.Equal(new[] { 5f, 5f, 5f, 5f, 5f }, result, 1e-5f);
        }

        // Тест 4: линейно возрастающий сигнал с окном 3.
        [Fact]
        public void Filter_RampSignal_ReturnsExpectedValues()
        {
            float[] data = { 1f, 2f, 3f, 4f, 5f };
            float[] expected = { 4f / 3f, 2f, 3f, 4f, 14f / 3f };

            float[] result = OfflineFilter.Filter(data, 3);

            AssertSignal.Equal(expected, result, 1e-5f);
        }

        // Тест 5: единичный импульс размазывается по окну длины 3.
        [Fact]
        public void Filter_UnitImpulse_ReturnsWindowAverage()
        {
            float[] data = { 0f, 0f, 0f, 1f, 0f, 0f, 0f };
            float[] expected = { 0f, 0f, 1f / 3f, 1f / 3f, 1f / 3f, 0f, 0f };

            float[] result = OfflineFilter.Filter(data, 3);

            AssertSignal.Equal(expected, result, 1e-5f);
        }

        // Тест 6: при окне 1 возвращается копия входного массива (новый объект).
        [Fact]
        public void Filter_WindowSizeOne_ReturnsCopyNotSameReference()
        {
            float[] data = { 1f, 2f, 3f, 4f };

            float[] result = OfflineFilter.Filter(data, 1);

            Assert.NotSame(data, result);
            AssertSignal.Equal(data, result, 1e-5f);
        }

        // Тест 7: нулевой, отрицательный и чётный размер окна вызывают ArgumentOutOfRangeException.
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(4)]
        public void Filter_InvalidWindowSize_ThrowsArgumentOutOfRangeException(int windowSize)
        {
            float[] data = { 1f, 2f, 3f };

            Assert.Throws<ArgumentOutOfRangeException>("windowSize", () => OfflineFilter.Filter(data, windowSize));
        }

        // Тест 8 (часть 1): null вместо массива вызывает ArgumentNullException.
        [Fact]
        public void Filter_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("data", () => OfflineFilter.Filter(null, 3));
        }

        // Тест 8 (часть 2): пустой массив на входе даёт пустой массив на выходе.
        [Fact]
        public void Filter_EmptyData_ReturnsEmptyArray()
        {
            float[] result = OfflineFilter.Filter(new float[0], 3);

            Assert.Empty(result);
        }

        // Тест 9 (Д): входной массив не изменяется после фильтрации.
        [Fact]
        public void Filter_ValidInput_DoesNotModifyInputArray()
        {
            float[] data = { 1f, 4f, -2f, 7f, 3f };
            float[] snapshot = (float[])data.Clone();

            OfflineFilter.Filter(data, 3);

            AssertSignal.Equal(snapshot, data, 0f);
        }
    }
}
