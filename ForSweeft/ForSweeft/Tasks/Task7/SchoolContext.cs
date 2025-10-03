using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ForSweeft.Tasks.Task7
{
    public class SchoolContext: DbContext
    {
        public DbSet<Teacher> Teacher { get; set; } = null!;
        public DbSet<Pupil> Pupil { get; set; } = null!;
        public DbSet<TeacherPupil> TeacherPupil { get; set; } = null!;



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-LBD478N;Database=Sweeft;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<TeacherPupil>()
                .HasKey(tp => new { tp.TeacherID, tp.PupilID });

            modelBuilder.Entity<TeacherPupil>()
                .HasOne(tp => tp.Teacher)
                .WithMany(t => t.TeacherPupil)
                .HasForeignKey(tp => tp.TeacherID);

            modelBuilder.Entity<TeacherPupil>()
                .HasOne(tp => tp.Pupil)
                .WithMany(p => p.TeacherPupil)
                .HasForeignKey(tp => tp.PupilID);
        }
        }

}

