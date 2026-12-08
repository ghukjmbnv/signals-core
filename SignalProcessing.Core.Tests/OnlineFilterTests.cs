using System;
using System.Collections.Generic;
using System.Linq;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет работу OnlineFilter (тесты 10–14).
    public class OnlineFilterTests
    {
        // Тест 10: фильтрация сигнала {1, 2, 3, 4, 5} с окном 3 одним вызовом.
        [Fact]
        public void Filter_SingleCall_ReturnsExpectedValues()
        {
            OnlineFilter filter = new OnlineFilter(3);
            float[] data = { 1f, 2f, 3f, 4f, 5f };
            float[] expected = { 1f, 4f / 3f, 2f, 3f, 4f };

            float[] result = filter.Filter(data);

            AssertSignal.Equal(expected, result, 1e-5f);
        }

        // Тест 11: фильтрация того же сигнала двумя последовательными вызовами.
        [Fact]
        public void Filter_TwoChunks_MatchesSingleCallResult()
        {
            OnlineFilter filter = new OnlineFilter(3);
            float[] expected = { 1f, 4f / 3f, 2f, 3f, 4f };

            float[] part1 = filter.Filter(new[] { 1f, 2f });
            float[] part2 = filter.Filter(new[] { 3f, 4f, 5f });
            float[] combined = part1.Concat(part2).ToArray();

            AssertSignal.Equal(expected, combined, 1e-5f);
        }

        // Тест 12: результат не зависит от размера фрагментов при потоковой подаче.
        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(100)]
        public void Filter_ChunkedRandomSignal_MatchesFullSignalResult(int chunkSize)
        {
            Random random = new Random(42);
            float[] data = new float[1000];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = (float)(random.NextDouble() * 10.0 - 5.0);
            }

            float[] fullResult = new OnlineFilter(7).Filter(data);

            OnlineFilter chunkFilter = new OnlineFilter(7);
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

        // Тест 13: онлайн-фильтр совпадает с офлайн-фильтром с задержкой на M = (windowSize - 1) / 2 отсчётов.
        [Fact]
        public void Filter_RandomSignal_MatchesOfflineWithDelay()
        {
            Random random = new Random(42);
            float[] data = new float[1000];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = (float)(random.NextDouble() * 10.0 - 5.0);
            }

            const int windowSize = 7;
            const int delay = (windowSize - 1) / 2;

            float[] offline = OfflineFilter.Filter(data, windowSize);
            float[] online = new OnlineFilter(windowSize).Filter(data);

            for (int i = delay; i < data.Length; i++)
            {
                Assert.True(
                    Math.Abs(offline[i - delay] - online[i]) <= 1e-5f,
                    $"Расхождение на индексе {i}: offline[{i - delay}]={offline[i - delay]}, online[{i}]={online[i]}.");
            }
        }

        // Тест 14: некорректный размер окна вызывает ArgumentOutOfRangeException.
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidWindowSize_ThrowsArgumentOutOfRangeException(int windowSize)
        {
            Assert.Throws<ArgumentOutOfRangeException>("windowSize", () => new OnlineFilter(windowSize));
        }


        // Тест 31: после вызова Reset фильтр полностью сбрасывает состояние предыдущего сигнала.
        [Fact]
        public void Reset_AfterPreviousSignal_MatchesFreshFilter()
        {
            OnlineFilter filter = new OnlineFilter(3);
            filter.Filter(new[] { 100f, 100f, 100f });
            filter.Reset();

            float[] result = filter.Filter(new[] { 1f, 2f, 3f, 4f, 5f });
            float[] expected = { 1f, 4f / 3f, 2f, 3f, 4f };

            AssertSignal.Equal(expected, result, 1e-5f);
        }

        // Тест 32: при окне размера 1 выходной сигнал совпадает со входным.
        [Fact]
        public void Filter_WindowSizeOne_ReturnsOriginalSignal()
        {
            OnlineFilter filter = new OnlineFilter(1);
            float[] data = { 1f, 2f, 3f, 4f, 5f };

            float[] result = filter.Filter(data);

            AssertSignal.Equal(data, result, 1e-5f);
        }

        // Тест 33 (Д): проверка отсутствия накопления ошибки округления в скользящей сумме double на 200 000 отсчётах.
        [Fact]
        public void Filter_LongHighOffsetSignal_DoesNotAccumulateRoundingError()
        {
            const int length = 200000;
            const int windowSize = 7;
            Random random = new Random(42);
            float[] data = new float[length];

            for (int i = 0; i < length; i++)
            {
                data[i] = (float)(900.0 + 200.0 * random.NextDouble());
            }

            float[] actual = new OnlineFilter(windowSize).Filter(data);

            // Вычисляем эталон прямым суммированием окна в double без скользящей суммы.
            for (int i = 0; i < length; i++)
            {
                double windowSum = 0.0;
                for (int k = 0; k < windowSize; k++)
                {
                    int idx = i - k;
                    windowSum += idx >= 0 ? data[idx] : data[0];
                }
                float expectedValue = (float)(windowSum / windowSize);
                float diff = Math.Abs(expectedValue - actual[i]);
                Assert.True(
                    diff <= 1e-3f,
                    $"Накоплена ошибка на индексе {i}: ожидалось {expectedValue}, получено {actual[i]}, разница {diff}.");
            }
        }
    }
}
