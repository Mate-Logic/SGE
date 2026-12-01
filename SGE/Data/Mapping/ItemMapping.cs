using Mapster;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeo de los objetos del depósito (<see cref="Item"/> → <see cref="ItemViewModel"/>).
    /// Lo usa ItemService con ProjectToType, así que cada expresión se traduce a SQL: por eso las
    /// navegaciones se comprueban con «!= null ? ... : ...» y no con «?.».
    /// Type, Name, Code, Description y OrientationId coinciden por nombre y no hace falta configurarlos;
    /// ImageUrl y DisplayName son calculados (solo get) y Mapster los ignora.
    /// </summary>
    public class ItemMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Item, ItemViewModel>()
                // Mapster compara nombres de forma exacta: «ID» del view model no coincide con «Id»
                .Map(dest => dest.ID, src => src.Id)
                // Nombre de la categoría (se trae en la misma consulta, sin Include)
                .Map(dest => dest.Category, src => src.Category != null ? src.Category.Name : "Sin Categoría")
                // Id de la imagen, para armar la URL /api/Images/{id}
                .Map(dest => dest.IdImageItem, src => src.ItemImage != null ? (int?)src.ItemImage.Id : null)
                // Orientación dueña (su depósito); null = uso general
                .Map(dest => dest.OrientationName, src => src.Orientation != null ? src.Orientation.Name : null);
        }
    }
}
