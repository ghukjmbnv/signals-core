using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет офлайн- и онлайн-медианные фильтры (тесты 41–46, Д.4).
    public class MedianFilterTests
    {
        // Тест 41: медианный фильтр полностью подавляет одиночный выброс.
        [Fact]
        public void OfflineMedian_SingleSpike_RemovesSpikeCompletely()
        {
            float[] data = { 1f, 1f, 1f, 9f, 1f, 1f, 1f };
            float[] expected = { 1f, 1f, 1f, 1f, 1f, 1f, 1f };

            float[] result = OfflineMedianFilter.Filter(data, 3);

            AssertSignal.Equal(expected, result, 1e-5f);
        }

        // Тест 42: медианный фильтр сохраняет резкую ступеньку без размытия.
        [Fact]
        public void OfflineMedian_StepSignal_PreservesSharpEdge()
        {
            float[] step = { 0f, 0f, 0f, 1f, 1f, 1f };

            float[] result = OfflineMedianFilter.Filter(step, 3);

            AssertSignal.Equal(step, result, 1e-5f);
        }

        // Тест 43: скользящее среднее в отличие от медианы размывает ступеньку.
        [Fact]
        public void OfflineAverage_StepSignal_BlursEdge()
        {
            float[] step = { 0f, 0f, 0f, 1f, 1f, 1f };

            float[] result = OfflineFilter.Filter(step, 3);

            bool differs = false;
            for (int i = 0; i < step.Length; i++)
            {
                if (Math.Abs(step[i] - result[i]) > 1e-5f)
                {
                    differs = true;
                    break;
                }
            }
            Assert.True(differs, "Ожидалось, что скользящее среднее размоет фронт ступеньки.");
        }

        // Тест 44: онлайн-медианный фильтр совпадает с офлайн-медианным с задержкой на 3 отсчёта (окно 7).
        [Fact]
        public void OnlineMedian_RandomSignal_MatchesOfflineWithDelay()
        {
            Random random = new Random(42);
            float[] data = new float[1000];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = (float)(random.NextDouble() * 10.0 - 5.0);
            }

            float[] offline = OfflineMedianFilter.Filter(data, 7);
            float[] online = new OnlineMedianFilter(7).Filter(data);

            for (int i = 3; i < data.Length; i++)
            {
                Assert.True(
                    Math.Abs(offline[i - 3] - online[i]) <= 1e-5f,
                    $"Расхождение на индексе {i}: offline[{i - 3}]={offline[i - 3]}, online[{i}]={online[i]}.");
            }
        }

        // Тест 45: подача сигнала фрагментами даёт тот же результат, что и подача целиком.
        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(100)]
        public void OnlineMedian_ChunkedSignal_MatchesFullSignal(int chunkSize)
        {
            Random random = new Random(42);
            float[] data = new float[500];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = (float)(random.NextDouble() * 10.0 - 5.0);
            }

            float[] fullResult = new OnlineMedianFilter(7).Filter(data);

            OnlineMedianFilter chunkFilter = new OnlineMedianFilter(7);
            List<float> chunkedResult = new List<float>(data.Length);
            for (int i = 0; i < data.Length; i += chunkSize)
            {
                int count = Math.Min(chunkSize, data.Length - i);
                float[] chunk = new float[count];
                Array.Copy(data, i, chunk, 0, count);
                chunkedResult.AddRange(chunkFilter.Filter(chunk));
            }

            AssertSignal.Equal(fullResult, chunkedResult.ToArray(), 1e-5f);
        }

        // Тест 46: некорректный размер окна (0, -1, чётный) вызывает ArgumentOutOfRangeException в обоих классах.
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(4)]
        public void MedianFilters_InvalidWindowSize_ThrowArgumentOutOfRangeException(int windowSize)
        {
            float[] data = { 1f, 2f, 3f };

            Assert.Throws<ArgumentOutOfRangeException>("windowSize", () => OfflineMedianFilter.Filter(data, windowSize));
            Assert.Throws<ArgumentOutOfRangeException>("windowSize", () => new OnlineMedianFilter(windowSize));
        }
    }
}
