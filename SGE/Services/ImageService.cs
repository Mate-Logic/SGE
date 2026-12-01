using MapsterMapper;
using SGE.Data;
using SGE.Data.DTOs;
using SGE.Data.Enums;
using SGE.Data.Models.Images;

namespace SGE.Services
{
    public interface IImageService
    {
        Task<bool> SaveImage(ImageUploadDto image);
    }

    public class ImageService : IImageService
    {
        private readonly SGEDbContext _context;
        private readonly IMapper _mapper;
        public ImageService(SGEDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<bool> SaveImage(ImageUploadDto upload)
        {
            try
            {
                // El mapeo (Data/Mapping/ImageMapping) crea la imagen según el tipo; acá se relaciona
                // con su salón, objeto o persona
                AbstractImage image;
                switch (upload.ImageType)
                {
                    case TypeImage.AreaImage:
                        var areaImage = _mapper.Map<AreaImage_Area>(upload);
                        var area = await _context.Areas.FindAsync(areaImage.AreaId);
                        if (area != null)
                        {
                            areaImage.Area = area;
                            area.ImageArea = areaImage;
                        }
                        image = areaImage;
                        break;

                    case TypeImage.ItemImage:
                        var itemImage = _mapper.Map<ItemImage_Item>(upload);
                        var item = await _context.Items.FindAsync(itemImage.ItemId);
                        if (item != null)
                        {
                            itemImage.Item = item;
                            item.ItemImage = itemImage;
                        }
                        image = itemImage;
                        break;

                    case TypeImage.ProfileImage:
                        var profileImage = _mapper.Map<ProfileImage_Person>(upload);
                        var person = await _context.People.FindAsync(profileImage.PersonId);
                        if (person != null)
                        {
                            profileImage.Person = person;
                            person.ProfileImage = profileImage;
                        }
                        image = profileImage;
                        break;

                    default:
                        return false;
                }

                // Agregar y guardar la imagen
                _context.Images.Add(image);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new InvalidOperationException("Error inesperado al guardar una Imagen.");
            }
        }
    }
}
