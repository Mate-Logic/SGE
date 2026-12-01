namespace SGE.Data.ViewModels
{
    public class AreaViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? CategoryName { get; set; }
        public int? ImageId { get; set; }
        /// <summary>
        /// URL de la foto del salón: el navegador la pide directo a /api/Images/{id}
        /// </summary>
        public string ImageUrl => ImageId.HasValue ? $"/api/Images/{ImageId}" : "/Images/ImageNotFound.png";
    }
}
