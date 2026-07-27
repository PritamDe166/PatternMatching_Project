using Pattern_matching.Domain.Enums;
using Pattern_matching.Domain.Models;

namespace Pattern_matching.TestData;

public static class SampleData
{
    // A default patient with age 18 used in several examples
    public static Patient DefaultPatient { get; } = new()
    {
        Id = 1,
        Name = "John Doe",
        Age = 18,
        IsActive = true
    };

    public static Patient Patient01 { get; } = new()
    {
        Id = 1,
        Name = "John Teenage Doe",
        Age = 17,
        IsActive = true
    };

    public static Patient Patient02 { get; } = new()
    {
        Id = 2,
        Name = "John Adult Doe",
        Age = 30,
        IsActive = true
    };

    public static Patient Patient03 { get; } = new()
    {
        Id = 3,
        Name = "John Senior Doe",
        Age = 65,
        IsActive = true
    };

    public static Patient Patient04 { get; } = new()
    {
        Id = 4,
        Name = "John Child Doe",
        Age = 7,
        IsActive = true
    };

    public static Appointment AppointmentDefault { get; } = new()
    {
        Id = 1,
        Status = AppointmentStatus.Completed,
        Patient = DefaultPatient
    };

    public static Appointment Appointment01 { get; } = new()
    {
        Id = 1,
        Status = AppointmentStatus.Completed,
        Patient = Patient01
    };

    public static Appointment Appointment02 { get; } = new()
    {
        Id = 2,
        Status = AppointmentStatus.Completed,
        Patient = Patient02
    };

    public static Appointment Appointment03 { get; } = new()
    {
        Id = 3,
        Status = AppointmentStatus.Completed,
        Patient = Patient03
    };

    public static Appointment Appointment04 { get; } = new()
    {
        Id = 4,
        Status = AppointmentStatus.Completed,
        Patient = Patient04
    };

    public static IEnumerable<Patient> GetAllPatients() => new[] { DefaultPatient, Patient01, Patient02, Patient03, Patient04 };
    public static IEnumerable<Appointment> GetAllAppointments() => new[] { AppointmentDefault, Appointment01, Appointment02, Appointment03, Appointment04 };
}
