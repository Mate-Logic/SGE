using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Models;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de las orientaciones (<see cref="Orientation"/>).
    /// Id, Name e IsActive coinciden por nombre (OrientationOptionDto y OrientationDto), y los DTO
    /// coinciden por nombre con sus view models.
    /// </summary>
    public class OrientationMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Los conteos de uso los completa OrientationService con consultas agregadas
            config.NewConfig<Orientation, OrientationDto>()
                .Ignore(dest => dest.AreaCount)
                .Ignore(dest => dest.StudentCount)
                .Ignore(dest => dest.EmatpCount)
                .Ignore(dest => dest.ItemCount);
        }
    }
}
