using System;
using System.Collections.Generic;
using System.Linq;
using TeacherInfoApp.Models;
using Microsoft.EntityFrameworkCore;

namespace TeacherInfoApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Teacher> Teachers => Set<Teacher>();
        public DbSet<Pupil> Pupils => Set<Pupil>();
        public DbSet<TeacherPupil> TeacherPupils => Set<TeacherPupil>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TeacherPupil>()
                .HasKey(tp => new { tp.TeacherId, tp.PupilId });

            modelBuilder.Entity<TeacherPupil>()
                .HasOne(tp => tp.Teacher)
                .WithMany(t => t.TeacherPupils)
                .HasForeignKey(tp => tp.TeacherId);

            modelBuilder.Entity<TeacherPupil>()
                .HasOne(tp => tp.Pupil)
                .WithMany(p => p.TeacherPupils)
                .HasForeignKey(tp => tp.PupilId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
