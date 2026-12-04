using Mapster;
using SGE.Data.DTOs;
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
            // Planta → DTO: Id, Name, Order, Width y Length coinciden por nombre.
            config.NewConfig<Floor, FloorDto>();

            // DTO → planta (alta y edición). El Id no se toma del formulario y los salones los ubica el plano.
            config.NewConfig<FloorFormDto, Floor>()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Areas);

            // Salón en el plano: de la categoría solo el nombre.
            config.NewConfig<Area, PlanAreaDto>()
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : null);

            // Computadora en el plano: el salón es LocationId (FloorPlanService solo trae las que tienen salón).
            config.NewConfig<Desktop, PlanDesktopDto>()
                .Map(dest => dest.AreaId, src => src.LocationId ?? 0);
        }
    }
}
