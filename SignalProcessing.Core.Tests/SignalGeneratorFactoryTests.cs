using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Этот тестовый класс проверяет создание генераторов фабрикой SignalGeneratorFactory (тесты 3–6).
    public class SignalGeneratorFactoryTests
    {
        // Класс-заглушка для проверки реакции фабрики на неподдерживаемый тип параметров.
        private sealed class FakeParameters : GeneratorParameters { }

        // Тест 3: фабрика создаёт SineGenerator для SineParameters.
        [Fact]
        public void Create_SineParameters_ReturnsSineGenerator()
        {
            GeneratorParameters parameters = new SineParameters { Period = 1f, Phase = 0f, Amplitude = 1f };

            ISignalGenerator generator = SignalGeneratorFactory.Create(parameters);

            Assert.IsType<SineGenerator>(generator);
        }

        // Тест 4: фабрика создаёт LineGenerator и NoiseGenerator для соответствующих параметров.
        [Fact]
        public void Create_LineAndNoiseParameters_ReturnsMatchingGenerators()
        {
            ISignalGenerator lineGen = SignalGeneratorFactory.Create(new LineParameters { K = 2f, B = 1f });
            ISignalGenerator noiseGen = SignalGeneratorFactory.Create(new NoiseParameters { Range = 1f });

            Assert.IsType<LineGenerator>(lineGen);
            Assert.IsType<NoiseGenerator>(noiseGen);
        }

        // Тест 5: передача null в фабрику вызывает ArgumentNullException.
        [Fact]
        public void Create_NullParameters_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("parameters", () => SignalGeneratorFactory.Create(null));
        }

        // Тест 6: неподдерживаемый тип параметров вызывает NotSupportedException с именем типа в сообщении.
        [Fact]
        public void Create_UnsupportedParameters_ThrowsNotSupportedException()
        {
            NotSupportedException ex = Assert.Throws<NotSupportedException>(
                () => SignalGeneratorFactory.Create(new FakeParameters()));

            Assert.Contains(nameof(FakeParameters), ex.Message);
        }
    }
}
