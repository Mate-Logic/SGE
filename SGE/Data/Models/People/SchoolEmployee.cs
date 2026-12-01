using SGE.Data.Models.Personal;
using SGE.Data.Models.People.PeopleAssets;

namespace SGE.Data.Models.People
{
    public class SchoolEmployee : Person
    {
        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
