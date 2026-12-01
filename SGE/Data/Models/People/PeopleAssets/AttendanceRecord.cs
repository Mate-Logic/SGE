using SGE.Data.Enums;

namespace SGE.Data.Models.People.PeopleAssets
{
    public class AttendanceRecord
    {
        public int Id { get; set; }
        public DateTime Time { get; set; }
        public TypeAttendance Type { get; set; }
    }
}
