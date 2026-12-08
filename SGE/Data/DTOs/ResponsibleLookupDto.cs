namespace SGE.Data.DTOs
{
    /// <summary>Qué pasa con un DNI al agregar un responsable.</summary>
    public enum ResponsibleLookupStatus
    {
        /// <summary>No hay ninguna cuenta con ese DNI: se crea el responsable.</summary>
        New,
        /// <summary>Ya es responsable (por ejemplo, de un hermano): solo se lo vincula.</summary>
        Existing,
        /// <summary>Ya es responsable de este estudiante.</summary>
        AlreadyLinked,
        /// <summary>El DNI es de una cuenta con otro rol (personal o estudiante).</summary>
        OtherRole
    }

    /// <summary>Resultado de buscar un DNI al agregar un responsable.</summary>
    public class ResponsibleLookupDto
    {
        public ResponsibleLookupStatus Status { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? CellPhoneNumber { get; set; }
        public string? Email { get; set; }
    }
}
