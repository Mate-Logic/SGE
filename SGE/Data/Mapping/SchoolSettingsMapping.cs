using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Models;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de los datos de la escuela (<see cref="SchoolSettings"/>).
    /// SchoolSettingsDto se arma en SchoolSettingsService combinando la fila guardada con los valores
    /// iniciales de SchoolOptions; los DTO coinciden por nombre con sus view models.
    /// </summary>
    public class SchoolSettingsMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // El formulario solo cambia los datos de la escuela: el logo, las funciones y la marca
            // de personalización los maneja el servicio
            config.NewConfig<SchoolProfileFormDto, SchoolSettings>()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.LogoUrl)
                .Ignore(dest => dest.EducationalEmailRequestsEnabled)
                .Ignore(dest => dest.ProfileCustomized);
        }
    }
}
