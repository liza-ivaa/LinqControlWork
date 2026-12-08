using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Variant3_University;

[Table("students")]
public class UniStudent
{
    [Key]
    [Column("id")]
    public int StudentId { get; set; }

    [Column("name")]
    public string StudentName { get; set; } = string.Empty;

    [Column("group_name")]
    public string AcademicGroup { get; set; } = string.Empty;

    public List<CourseEnrollment> Enrollments { get; set; } = new();
}

[Table("courses")]
public class StudyCourse
{
    [Key]
    [Column("id")]
    public int CourseId { get; set; }

    [Column("title")]
    public string CourseTitle { get; set; } = string.Empty;

    [Column("credits")]
    public short EctsCredits { get; set; }

    [Column("teacher")]
    public string LecturerName { get; set; } = string.Empty;

    public List<CourseEnrollment> Enrollments { get; set; } = new();
}

[Table("enrollments")]
public class CourseEnrollment
{
    [Key]
    [Column("id")]
    public int EnrollmentId { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("course_id")]
    public int CourseId { get; set; }

    [Column("grade")]
    public short? FinalScore { get; set; }

    [ForeignKey(nameof(StudentId))]
    public UniStudent? Student { get; set; }

    [ForeignKey(nameof(CourseId))]
    public StudyCourse? Course { get; set; }
}

public class FacultyRegistrySession : DbContext
{
    public DbSet<UniStudent> Students { get; set; }
    public DbSet<StudyCourse> Courses { get; set; }
    public DbSet<CourseEnrollment> Enrollments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=university_db;Username=postgres;Password=1234");
    }
}