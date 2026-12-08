namespace SignalProcessing.Core
{
    /// <summary>
    /// Задаёт общий интерфейс стратегии генерации одномерного сигнала по общим параметрам дискретизации.
    /// </summary>
    public interface ISignalGenerator
    {
        /// <summary>
        /// Генерирует одномерный сигнал с заданными параметрами дискретизации.
        /// </summary>
        /// <param name="sampling">Параметры дискретизации сигнала (частота квантования и длительность).</param>
        /// <returns>Сгенерированный экземпляр <see cref="SingleChannelSignal"/>.</returns>
        SingleChannelSignal Generate(SamplingParameters sampling);
    }
}
