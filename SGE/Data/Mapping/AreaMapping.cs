using Mapster;
using SGE.Data.Models.SchoolArea;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>Mapeo de los salones.</summary>
    public class AreaMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Area, AreaViewModel>()
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : "")
                .Map(dest => dest.ImageId, src => src.ImageArea != null ? (int?)src.ImageArea.Id : null);
        }
    }
}
