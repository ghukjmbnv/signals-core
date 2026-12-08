namespace SignalProcessing.Core
{
    /// <summary>
    /// Хранит индивидуальные параметры генератора треугольного сигнала.
    /// </summary>
    public sealed class TriangleParameters : GeneratorParameters
    {
        /// <summary>
        /// Получает или задаёт период треугольного сигнала, с.
        /// </summary>
        public float Period { get; set; }

        /// <summary>
        /// Получает или задаёт фазовый сдвиг, с.
        /// </summary>
        public float Phase { get; set; }

        /// <summary>
        /// Получает или задаёт амплитуду треугольного сигнала.
        /// </summary>
        public float Amplitude { get; set; }
    }
}
