using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Реализует паттерн Простая фабрика (Simple Factory) для создания генераторов сигналов по объекту параметров.
    /// </summary>
    public static class SignalGeneratorFactory
    {
        /// <summary>
        /// Создаёт конкретный генератор сигнала, соответствующий фактическому типу переданных параметров.
        /// </summary>
        /// <param name="parameters">Объект параметров генератора.</param>
        /// <returns>Экземпляр генератора, реализующий <see cref="ISignalGenerator"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="parameters"/> равен <c>null</c>.</exception>
        /// <exception cref="NotSupportedException">Выбрасывается, если для переданного типа параметров не зарегистрирован генератор.</exception>
        public static ISignalGenerator Create(GeneratorParameters parameters)
        {
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters), "Параметры генератора не могут быть null.");

            switch (parameters)
            {
                case SineParameters sine:
                    return new SineGenerator(sine.Period, sine.Phase, sine.Amplitude);
                case LineParameters line:
                    return new LineGenerator(line.K, line.B);
                case NoiseParameters noise:
                    return new NoiseGenerator(noise.Range, () => new Random());
                case SquareParameters square:
                    return new SquareGenerator(square.Period, square.Phase, square.Amplitude, square.DutyCycle);
                case SawtoothParameters sawtooth:
                    return new SawtoothGenerator(sawtooth.Period, sawtooth.Phase, sawtooth.Amplitude);
                case TriangleParameters triangle:
                    return new TriangleGenerator(triangle.Period, triangle.Phase, triangle.Amplitude);
                default:
                    throw new NotSupportedException($"Неподдерживаемый тип: {parameters.GetType().Name}");
            }
        }
    }
}
