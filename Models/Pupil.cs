using TeacherInfoApp.Models;

namespace TeacherInfoApp
{
    public class Pupil
    {
        public int PupilId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Gender { get; set; }
        public string? Class { get; set; }

        public ICollection<TeacherPupil> TeacherPupils { get; set; } = new List<TeacherPupil>();
    }

}
