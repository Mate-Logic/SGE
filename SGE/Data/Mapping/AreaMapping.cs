using Mapster;
using SGE.Data.Models.SchoolArea;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeo de los salones (<see cref="Area"/> → <see cref="AreaViewModel"/>).
    /// Lo usa AreaService con ProjectToType: la categoría y la imagen se traen en la misma consulta
    /// (antes se hacían dos consultas extra por cada salón). Id y Name coinciden por nombre.
    /// </summary>
    public class AreaMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Area, AreaViewModel>()
                // Vacío si no tiene categoría (AreasABM lo usa para filtrar)
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : "")
                // Id de la imagen del salón, para pedirla a /api/Images/{id}
                .Map(dest => dest.ImageId, src => src.ImageArea != null ? (int?)src.ImageArea.Id : null);
        }
    }
}
