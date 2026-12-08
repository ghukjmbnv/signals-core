namespace SignalProcessing.Core
{
    /// <summary>
    /// Хранит индивидуальные параметры генератора прямоугольного сигнала (меандра).
    /// </summary>
    public sealed class SquareParameters : GeneratorParameters
    {
        /// <summary>
        /// Получает или задаёт период меандра, с.
        /// </summary>
        public float Period { get; set; }

        /// <summary>
        /// Получает или задаёт фазовый сдвиг, с.
        /// </summary>
        public float Phase { get; set; }

        /// <summary>
        /// Получает или задаёт амплитуду прямоугольного сигнала.
        /// </summary>
        public float Amplitude { get; set; }

        /// <summary>
        /// Получает или задаёт коэффициент заполнения (доля положительного импульса в периоде, в интервале (0, 1)).
        /// </summary>
        public float DutyCycle { get; set; }
    }
}
