using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Models.SchoolArea;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de los salones (<see cref="Area"/>).
    /// Entidad → DTO: lo usa AreaService con ProjectToType; la categoría, la orientación y la imagen
    /// se traen en la misma consulta, y solo su nombre o su id.
    /// DTO ↔ view model (AreaViewModel, AreaDetailsViewModel, AreaFormViewModel) coinciden por nombre.
    /// </summary>
    public class AreaMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Listado (tabla y selectores). Id, Name, Location, AreaType, Width, Length y OrientationId coinciden por nombre.
            config.NewConfig<Area, AreaDto>()
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : null)
                .Map(dest => dest.OrientationName, src => src.Orientation != null ? src.Orientation.Name : null)
                // Id de la imagen del salón, para pedirla a /api/Images/{id}
                .Map(dest => dest.ImageId, src => src.ImageArea != null ? (int?)src.ImageArea.Id : null);

            // Detalle. Name, Location, AreaType, Width y Length coinciden por nombre.
            config.NewConfig<Area, AreaDetailsDto>()
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : null)
                .Map(dest => dest.OrientationName, src => src.Orientation != null ? src.Orientation.Name : null)
                .Map(dest => dest.ImageId, src => src.ImageArea != null ? (int?)src.ImageArea.Id : null);

            // Formulario de edición
            config.NewConfig<Area, AreaFormDto>()
                .Map(dest => dest.Category, src => src.Category != null ? src.Category.Name : null)
                .Map(dest => dest.OrientationName, src => src.Orientation != null ? src.Orientation.Name : null);

            // DTO → entidad (alta y edición). El Id no se toma del formulario y la categoría la
            // resuelve AreaService a partir del nombre.
            config.NewConfig<AreaFormDto, Area>()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Category!)
                .Ignore(dest => dest.Orientation!);
        }
    }
}
