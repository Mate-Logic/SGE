using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using SGE.Data.Enums;

namespace SGE.Data.Models.Personal
{
    public class Student : Person
    {
        public TypeShifts Shift { get; set; }
    }
}
