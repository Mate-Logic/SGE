namespace SGE.Data.DTOs
{
    /// <summary>
    /// Asistencia de un día de un empleado: cuántas entradas y salidas registró y en qué horario.
    /// </summary>
    public class AttendanceDayDto
    {
        public DateTime Date { get; set; }
        public int Entries { get; set; }
        public int Exits { get; set; }
        /// <summary>Hora del primer registro del día (entrada o salida), o null si no hay registros.</summary>
        public DateTime? FirstRecord { get; set; }
        /// <summary>Hora del último registro del día (entrada o salida), o null si no hay registros.</summary>
        public DateTime? LastRecord { get; set; }
    }
}
