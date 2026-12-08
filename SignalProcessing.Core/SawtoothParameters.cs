namespace SignalProcessing.Core
{
    /// <summary>
    /// Хранит индивидуальные параметры генератора пилообразного сигнала.
    /// </summary>
    public sealed class SawtoothParameters : GeneratorParameters
    {
        /// <summary>
        /// Получает или задаёт период пилообразного сигнала, с.
        /// </summary>
        public float Period { get; set; }

        /// <summary>
        /// Получает или задаёт фазовый сдвиг, с.
        /// </summary>
        public float Phase { get; set; }

        /// <summary>
        /// Получает или задаёт амплитуду пилообразного сигнала.
        /// </summary>
        public float Amplitude { get; set; }
    }
}
