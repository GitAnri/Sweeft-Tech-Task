using Microsoft.EntityFrameworkCore;
using TeacherInfoApp.Data;
using TeacherInfoApp.Models;

namespace TeacherInfoApp.Helper
{
    public static class TeacherRepository
    {
        public static async Task<Teacher[]> GetAllTeachersByStudent(AppDbContext db, string studentName)
        {
            var normalized = studentName.Trim().ToLowerInvariant();
            return await db.Teachers
                .Where(t => t.TeacherPupils.Any(tp => tp.Pupil.FirstName.ToLower() == normalized))
                .ToArrayAsync();
        }
    }

}
