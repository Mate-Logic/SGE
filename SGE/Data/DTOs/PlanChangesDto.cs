namespace SGE.Data.DTOs
{
    /// <summary>
    /// Cambios del editor del plano que se guardan juntos (guardado automático). El editor trabaja en
    /// memoria y cada tanto manda lo que cambió desde el último guardado.
    /// </summary>
    public class PlanChangesDto
    {
        /// <summary>Salones nuevos (Id negativo, temporal) o modificados, con su estado completo.</summary>
        public List<PlanAreaChangeDto> Areas { get; set; } = new();

        /// <summary>Salones guardados que se eliminaron en el editor.</summary>
        public List<int> DeletedAreaIds { get; set; } = new();

        /// <summary>Computadoras que se acomodaron (o volvieron a la posición automática).</summary>
        public List<PlanDesktopChangeDto> Desktops { get; set; } = new();
    }

    /// <summary>
    /// Estado de un salón en el editor. Id negativo: salón nuevo, todavía sin guardar.
    /// </summary>
    public class PlanAreaChangeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? FloorId { get; set; }
        public decimal? PlanX { get; set; }
        public decimal? PlanY { get; set; }
        public decimal? Width { get; set; }
        public decimal? Length { get; set; }
    }

    /// <summary>
    /// Posición de una computadora dentro de su salón (null: posición automática).
    /// </summary>
    public class PlanDesktopChangeDto
    {
        public int Id { get; set; }
        public decimal? PlanX { get; set; }
        public decimal? PlanY { get; set; }
    }
}
