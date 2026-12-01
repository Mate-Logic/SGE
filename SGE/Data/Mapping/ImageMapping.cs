using Mapster;
using SGE.Data.DTOs;
using SGE.Data.Models.Images;

namespace SGE.Data.Mapping
{
    /// <summary>
    /// Mapeos de las imágenes subidas (<see cref="ImageUploadDto"/> → entidad según el tipo).
    /// ImageType, ImageName, TypeFile e ImageContent coinciden por nombre.
    /// </summary>
    public class ImageMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<ImageUploadDto, AreaImage_Area>()
                .Map(dest => dest.AreaId, src => src.ReferenceId);

            config.NewConfig<ImageUploadDto, ItemImage_Item>()
                .Map(dest => dest.ItemId, src => src.ReferenceId);

            config.NewConfig<ImageUploadDto, ProfileImage_Person>()
                .Map(dest => dest.PersonId, src => src.PersonId ?? string.Empty);
        }
    }
}
