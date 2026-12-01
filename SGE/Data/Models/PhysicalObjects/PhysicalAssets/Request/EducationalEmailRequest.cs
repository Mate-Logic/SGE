using SGE.Data.Models.Personal;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGE.Data.Models.PhysicalObjects.PhysicalAssets.Request
{
    /// <summary>
    /// Pedido de correo educativo de una persona registrada (cualquier rol de la escuela salvo los
    /// tutores). Sus datos (nombre, DNI, curso, ...) se leen de la persona: la solicitud no los copia.
    /// </summary>
    public class EducationalEmailRequest : RequestEMATP
    {
        /// <summary>FK de la persona que pide el correo (obligatoria)</summary>
        public string RequesterId { get; set; } = null!;

        [ForeignKey(nameof(RequesterId))]
        public Person Requester { get; set; } = null!;
    }
}
