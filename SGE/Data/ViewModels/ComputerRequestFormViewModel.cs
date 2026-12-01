using SGE.Data.Enums;

namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Formulario para reportar una solicitud sobre una computadora (instalación o fallo).
    /// La computadora y el profesor no viajan en el formulario: los pone el servicio.
    /// </summary>
    public class ComputerRequestFormViewModel
    {
        public TypeRequest Type { get; set; } = TypeRequest.ProgramInstallation;
        public string? ShortDescription { get; set; }
        public string? FailureDescription { get; set; }
        public FailurePreority Preority { get; set; }
        public string? NameProgram { get; set; }
        public string? VersionProgram { get; set; }
    }
}
