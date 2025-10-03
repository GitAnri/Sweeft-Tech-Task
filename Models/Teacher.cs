using TeacherInfoApp.Models;

namespace TeacherInfoApp.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Gender { get; set; }
        public string? Subject { get; set; }

        public ICollection<TeacherPupil> TeacherPupils { get; set; } = new List<TeacherPupil>();
    }
}
