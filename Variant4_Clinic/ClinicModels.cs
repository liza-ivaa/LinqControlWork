using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Variant4_Clinic;

[Table("doctors")]
public class ClinicDoctor
{
    [Key]
    [Column("id")]
    public int DoctorId { get; set; }

    [Column("name")]
    public string DoctorName { get; set; } = string.Empty;

    [Column("specialty")]
    public string MedicalSpecialty { get; set; } = string.Empty;

    public List<PatientAppointment> Appointments { get; set; } = new();
}

[Table("patients")]
public class ClinicPatient
{
    [Key]
    [Column("id")]
    public int PatientId { get; set; }

    [Column("name")]
    public string PatientName { get; set; } = string.Empty;

    [Column("birth_year")]
    public short BirthYear { get; set; }

    public List<PatientAppointment> Appointments { get; set; } = new();
}

[Table("appointments")]
public class PatientAppointment
{
    [Key]
    [Column("id")]
    public int AppointmentId { get; set; }

    [Column("doctor_id")]
    public int DoctorId { get; set; }

    [Column("patient_id")]
    public int PatientId { get; set; }

    [Column("appointment_date")]
    public DateTime VisitTimestamp { get; set; }

    [Column("cost")]
    public decimal? ServiceCost { get; set; }

    [ForeignKey(nameof(DoctorId))]
    public ClinicDoctor? Doctor { get; set; }

    [ForeignKey(nameof(PatientId))]
    public ClinicPatient? Patient { get; set; }
}

public class MedCenterSession : DbContext
{
    public DbSet<ClinicDoctor> Doctors { get; set; }
    public DbSet<ClinicPatient> Patients { get; set; }
    public DbSet<PatientAppointment> Appointments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=clinic_db;Username=postgres;Password=1234");
    }
}