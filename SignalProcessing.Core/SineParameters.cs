namespace SignalProcessing.Core
{
    /// <summary>
    /// Хранит индивидуальные параметры генератора синусоидального сигнала.
    /// </summary>
    public sealed class SineParameters : GeneratorParameters
    {
        /// <summary>
        /// Получает или задаёт период синусоиды, с.
        /// </summary>
        public float Period { get; set; }

        /// <summary>
        /// Получает или задаёт фазовый сдвиг синусоиды, с.
        /// </summary>
        public float Phase { get; set; }

        /// <summary>
        /// Получает или задаёт амплитуду (масштабирующий коэффициент) синусоиды.
        /// </summary>
        public float Amplitude { get; set; }
    }
}
