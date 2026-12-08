namespace SignalProcessing.Core
{
    /// <summary>
    /// Хранит индивидуальные параметры генератора линейного сигнала y(t) = K * t + B.
    /// </summary>
    public sealed class LineParameters : GeneratorParameters
    {
        /// <summary>
        /// Получает или задаёт угловой коэффициент наклона прямой (в единицах сигнала в секунду).
        /// </summary>
        public float K { get; set; }

        /// <summary>
        /// Получает или задаёт свободный член (значение сигнала при t = 0).
        /// </summary>
        public float B { get; set; }
    }
}
