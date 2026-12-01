using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Models.PhysicalObjects;
using SGE.Data.ViewModels;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de los objetos del depósito (<see cref="Item"/>).
    /// Entidad → DTO: lo usa ItemService con ProjectToType, así que cada expresión se traduce a SQL
    /// (por eso las navegaciones se comprueban con «!= null ? ... : ...» y no con «?.»).
    /// DTO → view model: lo usan las pantallas con IMapper.
    /// Lo que coincide por nombre no hace falta configurarlo.
    /// </summary>
    public class ItemMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Entidad → DTO (listado y detalle)
            config.NewConfig<Item, ItemDto>()
                // Nombre de la categoría (se trae en la misma consulta, sin Include)
                .Map(dest => dest.Category, src => src.Category != null ? src.Category.Name : "Sin Categoría")
                // Id de la imagen, para armar la URL /api/Images/{id}
                .Map(dest => dest.ImageId, src => src.ItemImage != null ? (int?)src.ItemImage.Id : null)
                // Orientación dueña (su depósito); null = uso general
                .Map(dest => dest.OrientationName, src => src.Orientation != null ? src.Orientation.Name : null);

            // DTO → view model. ImageUrl y DisplayName son calculados (solo get) y Mapster los ignora.
            config.NewConfig<ItemDto, ItemViewModel>()
                // Mapster compara nombres de forma exacta: «ID» del view model no coincide con «Id»
                .Map(dest => dest.ID, src => src.Id)
                .Map(dest => dest.IdImageItem, src => src.ImageId);

            // Objetos para reservar en un préstamo. La disponibilidad la calcula LoanService.
            config.NewConfig<ReturnableItem, LoanableItemDto>()
                .Map(dest => dest.Category, src => src.Category != null ? src.Category.Name : null)
                .Map(dest => dest.OrientationName, src => src.Orientation != null ? src.Orientation.Name : null)
                .Ignore(dest => dest.Available);

            // Alta: ItemFormViewModel → ItemFormDto coincide por nombre.
            // DTO → entidad: el tipo (retornable o consumible) define la clase; la categoría la resuelve
            // ItemService a partir del nombre.
            config.NewConfig<ItemFormDto, ReturnableItem>()
                .Ignore(dest => dest.Category!);

            config.NewConfig<ItemFormDto, ConsumableItem>()
                .Ignore(dest => dest.Category!);
        }
    }
}
