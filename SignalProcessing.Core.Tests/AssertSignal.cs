using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот вспомогательный класс сравнивает массивы вещественных чисел с заданным допуском и выводит индекс расхождения.
    internal static class AssertSignal
    {
        public static void Equal(float[] expected, float[] actual, float tolerance = 1e-5f)
        {
            Assert.NotNull(expected);
            Assert.NotNull(actual);
            Assert.True(
                expected.Length == actual.Length,
                $"Длины массивов не совпадают: ожидалось {expected.Length}, получено {actual.Length}.");

            for (int i = 0; i < expected.Length; i++)
            {
                float diff = Math.Abs(expected[i] - actual[i]);
                Assert.True(
                    diff <= tolerance,
                    $"Расхождение на индексе {i}: ожидалось {expected[i]}, получено {actual[i]} (разница {diff} > допуска {tolerance}).");
            }
        }
    }
}
