using TeacherInfoApp.Models;

namespace TeacherInfoApp.Models
{
    public class TeacherPupil
    {
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;
        public int PupilId { get; set; }
        public Pupil Pupil { get; set; } = null!;
    }
}
