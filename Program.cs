using Microsoft.EntityFrameworkCore;
using System;
using TeacherInfoApp;
using TeacherInfoApp.Data;
using TeacherInfoApp.Helper;
using TeacherInfoApp.Models;

class Program
{
    static async Task Main(string[] args)
    {
        #region teacher
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("SchoolDB") 
            .Options;

        using var db = new AppDbContext(options);

        var teacher1 = new Teacher { FirstName = "Mariam", LastName = "Natidze" };
        var teacher2 = new Teacher { FirstName = "Zurab", LastName = "Bitadze" };
        var teacher3 = new Teacher { FirstName = "Nikoloz", LastName = "Baghashvili" };
        var pupil1 = new Pupil { FirstName = "Giorgi", LastName = "Gvetadze" };
        var pupil2 = new Pupil { FirstName = "Nika", LastName = "Nikadze" };

        db.Teachers.AddRange(teacher1, teacher2, teacher3);
        db.Pupils.Add(pupil1);
        db.Pupils.Add(pupil2);
        db.TeacherPupils.Add(new TeacherPupil { Teacher = teacher1, Pupil = pupil1 });
        db.TeacherPupils.Add(new TeacherPupil { Teacher = teacher2, Pupil = pupil1 });
        db.TeacherPupils.Add(new TeacherPupil { Teacher = teacher3, Pupil = pupil2 });

        await db.SaveChangesAsync();

        var georgeTeachers = await TeacherRepository.GetAllTeachersByStudent(db, "Giorgi");
        foreach (var t in georgeTeachers)
            Console.WriteLine($"{t.FirstName} {t.LastName}");
        Console.WriteLine("");
        #endregion 

        #region country  

        Console.WriteLine("Generating country files...");
        await CountryHelper.GenerateCountryDataFiles();
        Console.WriteLine("");

        #endregion

        #region neo

        await Neo.RunSimulation();

        #endregion
    }
}
