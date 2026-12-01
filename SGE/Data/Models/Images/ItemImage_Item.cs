using SGE.Data.Models.PhysicalObjects;
using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Models.Images
{
    public class ItemImage_Item : AbstractImage
    {
        [Required]
        public Item Item { get; set; } = null!;
        public int ItemId { get; set; }
    }
}
