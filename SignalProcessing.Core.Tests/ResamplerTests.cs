using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет ресамплинг сигналов линейной интерполяцией (тесты 34–40).
    public class ResamplerTests
    {
        // Тест 34: при совпадении новой и исходной частоты отсчёты совпадают с исходными.
        [Fact]
        public void Resample_SameFrequency_ReturnsSameSamples()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { 1f, 3f, -2f, 5f }, 10f);

            SingleChannelSignal result = Resampler.Resample(signal, 10f);

            Assert.Equal(10f, result.Frequency, 5);
            AssertSignal.Equal(signal.Data, result.Data, 1e-5f);
        }

        // Тест 35: повышение частоты в 2 раза (1 Гц -> 2 Гц).
        [Fact]
        public void Resample_UpsampleDoubleFrequency_InterpolatesMidpoints()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { 0f, 2f, 4f, 8f }, 1f);

            SingleChannelSignal result = Resampler.Resample(signal, 2f);

            Assert.Equal(2f, result.Frequency, 5);
            AssertSignal.Equal(new[] { 0f, 1f, 2f, 3f, 4f, 6f, 8f }, result.Data, 1e-5f);
        }

        // Тест 36: понижение частоты в 2 раза (2 Гц -> 1 Гц).
        [Fact]
        public void Resample_DownsampleHalfFrequency_SelectsEverySecondSample()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { 0f, 1f, 2f, 3f, 4f }, 2f);

            SingleChannelSignal result = Resampler.Resample(signal, 1f);

            Assert.Equal(1f, result.Frequency, 5);
            AssertSignal.Equal(new[] { 0f, 2f, 4f }, result.Data, 1e-5f);
        }

        // Тест 37: нецелое отношение частот (3 Гц -> 2 Гц).
        [Fact]
        public void Resample_NonIntegerRatio_InterpolatesCorrectly()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { 0f, 3f, 6f, 9f }, 3f);

            SingleChannelSignal result = Resampler.Resample(signal, 2f);

            Assert.Equal(2f, result.Frequency, 5);
            AssertSignal.Equal(new[] { 0f, 4.5f, 9f }, result.Data, 1e-5f);
        }

        // Тест 38: линейная функция y = 2t + 1 воспроизводится точно при любой новой частоте.
        [Fact]
        public void Resample_LinearSignal_PreservesLinearFunction()
        {
            float[] data = new float[100];
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / 100f;
                data[i] = 2f * t + 1f;
            }
            SingleChannelSignal signal = new SingleChannelSignal(data, 100f);

            SingleChannelSignal result = Resampler.Resample(signal, 37f);

            Assert.Equal(37f, result.Frequency, 5);
            for (int j = 0; j < result.Data.Length; j++)
            {
                float t = j / 37f;
                float expected = 2f * t + 1f;
                Assert.True(
                    Math.Abs(expected - result.Data[j]) <= 1e-4f,
                    $"Отклонение на индексе {j}: ожидалось {expected}, получено {result.Data[j]}.");
            }
        }

        // Тест 39 (часть 1): сигнал из одного отсчёта остаётся одним тем же отсчётом.
        [Fact]
        public void Resample_SingleSample_ReturnsSingleSample()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { 42f }, 10f);

            SingleChannelSignal result = Resampler.Resample(signal, 25f);

            Assert.Equal(25f, result.Frequency, 5);
            AssertSignal.Equal(new[] { 42f }, result.Data, 1e-5f);
        }

        // Тест 39 (часть 2): пустой сигнал остаётся пустым с новой частотой.
        [Fact]
        public void Resample_EmptySignal_ReturnsEmptySignal()
        {
            SingleChannelSignal signal = new SingleChannelSignal(new float[0], 10f);

            SingleChannelSignal result = Resampler.Resample(signal, 25f);

            Assert.Equal(25f, result.Frequency, 5);
            Assert.Empty(result.Data);
        }

        // Тест 40 (часть 1): нулевая или отрицательная новая частота вызывает ArgumentOutOfRangeException.
        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Resample_NonPositiveFrequency_ThrowsArgumentOutOfRangeException(float newFrequency)
        {
            SingleChannelSignal signal = new SingleChannelSignal(new[] { 1f, 2f }, 10f);

            Assert.Throws<ArgumentOutOfRangeException>("newFrequency", () => Resampler.Resample(signal, newFrequency));
        }

        // Тест 40 (часть 2): null вместо сигнала вызывает ArgumentNullException.
        [Fact]
        public void Resample_NullSignal_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("signal", () => Resampler.Resample(null, 10f));
        }
    }
}
