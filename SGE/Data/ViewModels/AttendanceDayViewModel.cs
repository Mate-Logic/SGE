namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Asistencia de un día: cuántas entradas y salidas se registraron.
    /// </summary>
    public class AttendanceDayViewModel
    {
        public DateTime Date { get; set; }
        public int Entries { get; set; }
        public int Exits { get; set; }
    }
}
