namespace SGE.Data.ViewModels
{
    /// <summary>
    /// Orientación con su uso, para la pantalla de administración de orientaciones.
    /// </summary>
    public class OrientationViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int AreaCount { get; set; }
        public int StudentCount { get; set; }
        public int EmatpCount { get; set; }
        public int ItemCount { get; set; }
        /// <summary>Si está asignada a algo (en ese caso no se puede eliminar, solo desactivar).</summary>
        public bool InUse => AreaCount + StudentCount + EmatpCount + ItemCount > 0;
    }
}
