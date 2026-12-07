using System;
using System.IO;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет запись и чтение сигналов через временные файлы (тесты 15–17).
    public class SignalFileTests : IDisposable
    {
        private readonly string _filePath;

        public SignalFileTests()
        {
            // Создаём уникальный временный файл перед каждым тестом.
            _filePath = Path.GetTempFileName();
        }

        public void Dispose()
        {
            // Удаляем временный файл после каждого теста.
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }

        // Тест 15: запись сигнала и обратное чтение сохраняют частоту и все значения.
        [Fact]
        public void WriteAndRead_ValidSignal_PreservesFrequencyAndData()
        {
            SingleChannelSignal original = new SingleChannelSignal(new[] { 0.5f, -1.25f, 3f, 0.1f }, 250f);

            SingleChannelSignalWriter.Write(original, _filePath);
            SingleChannelSignal loaded = SingleChannelSignalReader.Read(_filePath);

            Assert.Equal(original.Frequency, loaded.Frequency, 5);
            AssertSignal.Equal(original.Data, loaded.Data, 1e-5f);
        }

        // Тест 16: файл только с одной строкой частоты даёт сигнал с пустым массивом отсчётов.
        [Fact]
        public void Read_OnlyFrequencyLine_ReturnsEmptySignal()
        {
            File.WriteAllText(_filePath, "100\n");

            SingleChannelSignal loaded = SingleChannelSignalReader.Read(_filePath);

            Assert.Equal(100f, loaded.Frequency, 5);
            Assert.Empty(loaded.Data);
        }

        // Тест 17: пустой файл, нечисловая строка или нулевая частота вызывают InvalidDataException.
        [Theory]
        [InlineData("")]
        [InlineData("100\n1.0\nabc\n2.0")]
        [InlineData("0\n1.0\n2.0")]
        public void Read_InvalidFileContent_ThrowsInvalidDataException(string content)
        {
            File.WriteAllText(_filePath, content);

            Assert.Throws<InvalidDataException>(() => SingleChannelSignalReader.Read(_filePath));
        }
    }
}
