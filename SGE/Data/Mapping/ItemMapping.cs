using Mapster;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>Mapeo de los objetos del depósito.</summary>
    public class ItemMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Item, ItemViewModel>()
                .Map(dest => dest.ID, src => src.Id)
                .Map(dest => dest.Category, src => src.Category != null ? src.Category.Name : "Sin Categoría")
                .Map(dest => dest.IdImageItem, src => src.ItemImage != null ? (int?)src.ItemImage.Id : null)
                .Map(dest => dest.OrientationName, src => src.Orientation != null ? src.Orientation.Name : null);
        }
    }
}
