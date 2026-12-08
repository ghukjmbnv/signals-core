namespace SignalProcessing.Core
{
    /// <summary>
    /// Хранит индивидуальные параметры генератора равномерного белого шума.
    /// </summary>
    public sealed class NoiseParameters : GeneratorParameters
    {
        /// <summary>
        /// Получает или задаёт размах шума R (значения лежат в отрезке [-R, R]).
        /// </summary>
        public float Range { get; set; }
    }
}
