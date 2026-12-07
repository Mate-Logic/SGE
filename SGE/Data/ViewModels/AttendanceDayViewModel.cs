namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Asistencia de un día: cuántas entradas y salidas se registraron y en qué horario.
    /// </summary>
    public class AttendanceDayViewModel
    {
        public DateTime Date { get; set; }
        public int Entries { get; set; }
        public int Exits { get; set; }
        public DateTime? FirstRecord { get; set; }
        public DateTime? LastRecord { get; set; }

        /// <summary>Total de registros del día (para la intensidad del color).</summary>
        public int Total => Entries + Exits;
    }
}
