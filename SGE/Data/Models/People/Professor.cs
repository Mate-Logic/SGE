using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using SGE.Data.Enums;
using SGE.Data.Models.People;
using SGE.Data.Models.People.PeopleAssets;

namespace SGE.Data.Models.Personal
{
    public class Professor : SchoolEmployee
    {
        [StringLength(255)]
        public EducationLevels? EducationLevel { get; set; }
    }
}
