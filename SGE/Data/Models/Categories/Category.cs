using SGE.Data.Enums;

namespace SGE.Data.Models.Categories
{
    public abstract class Category
    {
        public int Id { get; set; }
        public TypeCategory Type { get; set; }
        public string Name { get; set; } = null!;
    }
}
