
using Pattern_matching.Domain.Enums;

namespace Pattern_matching.Domain.Models;

public class Appointment
{
    public int Id { get; init; }
    public AppointmentStatus Status { get; init; }
    public Patient? Patient { get; init; }
}
