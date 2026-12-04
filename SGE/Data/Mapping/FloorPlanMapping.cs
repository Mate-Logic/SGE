using Mapster;
using SGE.Data.DTOs;
using SGE.Data.ViewModels;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.Models.SchoolArea;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos del plano del edificio: plantas (<see cref="Floor"/>), salones y computadoras de escritorio
    /// ubicados en él. Los DTO y los view models coinciden por nombre.
    /// </summary>
    public class FloorPlanMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Planta → DTO: Id, Name y Order coinciden por nombre.
            config.NewConfig<Floor, FloorDto>();

            // DTO → planta (alta y cambio de nombre). El Id no se toma del formulario, el orden lo pone
            // el servicio y los salones se ubican desde el plano.
            config.NewConfig<FloorFormDto, Floor>()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Order)
                .Ignore(dest => dest.Areas);

            // Salón en el plano: de la categoría solo el nombre.
            config.NewConfig<Area, PlanAreaDto>()
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : null);

            // Computadora en el plano: el salón es LocationId (FloorPlanService solo trae las que tienen salón).
            config.NewConfig<Desktop, PlanDesktopDto>()
                .Map(dest => dest.AreaId, src => src.LocationId ?? 0);

            // Cambios del editor (guardado automático): el estado del salón y de la computadora en la pantalla
            // coincide por nombre con lo que se guarda.
            config.NewConfig<PlanAreaViewModel, PlanAreaChangeDto>();
            config.NewConfig<PlanDesktopViewModel, PlanDesktopChangeDto>();
        }
    }
}
