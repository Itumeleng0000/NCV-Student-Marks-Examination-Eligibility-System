using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace NCV_STUDENT_MARKS_AND_EXAMINATION_ELIGIBILITY_MANAGEMENT_SYSTEM
{
    public  class AppDBContext : DbContext
    {
      public   DbSet<STUDENT> STUDENTS { get; set; }

        public DbSet <CourseClass> Courses { get; set; }

        public DbSet <SubjectClass> Subject { get; set; }

        public DbSet <StudentSubject> StudentSubject { get; set; }

        public DbSet <StudentMarks> StudentMarks { get; set; }


        //is for one to many relationship
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //course relationship for one to many 
            modelBuilder.Entity<SubjectClass>()
                .HasOne(s => s.Course)
                .WithMany(c => c.Subject)
                .HasForeignKey(s => s.Course_ID);

            //student relationship for many to many 
            modelBuilder .Entity <StudentSubject>().HasOne (p=>p.Student).WithMany().HasForeignKey(s => s.Student_ID);
            //subject relationship
            modelBuilder .Entity <StudentSubject >().HasOne (v=>v.Subject ).WithMany().HasForeignKey(v=>v.Subject_ID);

            //relationship btwn studentsubject and student marks
            modelBuilder.Entity<StudentMarks>().HasOne(h => h.StudentSubjectDetails).WithMany().HasForeignKey(h => h.Student_Subject);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=NCVStudentManagementDB;Trusted_Connection=True;TrustServerCertificate=True;");

        }

    }
}
