using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;


namespace Assignment3 {
    public partial class StudentContext : DbContext
    {
        public StudentContext()
        {
        }

        public StudentContext(DbContextOptions<StudentContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Course> Courses { get; set; }

        public virtual DbSet<Grade> Grades { get; set; }

        public virtual DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("Data Source=dat154.hvl.no,1443;Initial Catalog=dat154;User Id=dat154_rw;Password=dat154_rw;TrustServerCertificate=True");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.UseCollation("Danish_Norwegian_CI_AS");

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.Coursecode).HasName("pk_course");

                entity.ToTable("course");

                entity.Property(e => e.Coursecode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("coursecode");
                entity.Property(e => e.Coursename)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("coursename");
                entity.Property(e => e.Semester)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("semester");
                entity.Property(e => e.Teacher)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("teacher");
            });

            modelBuilder.Entity<Grade>(entity =>
            {
                entity.HasKey(e => new { e.Coursecode, e.Studentid }).HasName("pk_grade");

                entity.ToTable("grade");

                entity.Property(e => e.Coursecode)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("coursecode");
                entity.Property(e => e.Studentid).HasColumnName("studentid");
                entity.Property(e => e.Grade1)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength()
                    .HasColumnName("grade");

                entity.HasOne(d => d.CoursecodeNavigation).WithMany(p => p.Grades)
                    .HasForeignKey(d => d.Coursecode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_course");

                entity.HasOne(d => d.Student).WithMany(p => p.Grades)
                    .HasForeignKey(d => d.Studentid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk_student");
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("Primary");

                entity.ToTable("student");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("id");
                entity.Property(e => e.Studentage).HasColumnName("studentage");
                entity.Property(e => e.Studentname)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("studentname");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }

    // entity classes

    public partial class Student
    {
        public int Id { get; set; }

        public string Studentname { get; set; } = null!;

        public int Studentage { get; set; }

        public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
    public partial class Grade
    {
        public int Studentid { get; set; }

        public string Coursecode { get; set; } = null!;

        public string Grade1 { get; set; } = null!;

        public virtual Course CoursecodeNavigation { get; set; } = null!;

        public virtual Student Student { get; set; } = null!;
    }

    public partial class Course
    {
        public string Coursecode { get; set; } = null!;

        public string Coursename { get; set; } = null!;

        public string Semester { get; set; } = null!;

        public string Teacher { get; set; } = null!;

        public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}