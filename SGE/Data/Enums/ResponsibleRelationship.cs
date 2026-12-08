using System.ComponentModel.DataAnnotations;

namespace SGE.Data.Enums
{
    /// <summary>Parentesco del responsable con el estudiante.</summary>
    public enum ResponsibleRelationship
    {
        [Display(Name = "Madre")]
        Mother = 0,

        [Display(Name = "Padre")]
        Father = 1,

        [Display(Name = "Abuelo/a")]
        Grandparent = 2,

        [Display(Name = "Tío/a")]
        UncleOrAunt = 3,

        [Display(Name = "Hermano/a")]
        Sibling = 4,

        [Display(Name = "Otro familiar")]
        OtherRelative = 5,

        [Display(Name = "Sin parentesco")]
        NonRelative = 6
    }
}
