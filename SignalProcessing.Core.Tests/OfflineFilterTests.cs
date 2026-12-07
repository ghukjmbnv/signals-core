using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет работу офлайн-фильтра скользящего среднего.
    public class OfflineFilterTests
    {
        [Fact]
        public void Filter_ConstantSignal_ReturnsSameConstant()
        {
            // Arrange
            float[] data = { 5f, 5f, 5f, 5f, 5f };

            // Act
            float[] result = OfflineFilter.Filter(data, 3);

            // Assert
            AssertSignal.Equal(data, result, 1e-5f);
        }
    }
}
