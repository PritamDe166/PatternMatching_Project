
using Pattern_matching.Domain.Models;
using Pattern_matching.Domain.Enums;
using System.Reflection.Metadata.Ecma335;

namespace Pattern_matching.Lessons;

public class Lesson05_RelationalPattern
{
    public static void Run()
    {
        Introduction();
        TraditionalRelationalMatching();
        RelationalPatternMatching();
        SwitchExpressionRelationalPatternMatching();
    }

    public static void Introduction()
    {
        PrintHeading("Lesson 05 - Relational Patterns");
        Console.WriteLine("""
            In this lesson, we'll learn:
            
            - What are relational patterns
            - How to use relational patterns in switch statements
            - How to use relational patterns in if statements
            - Real-world examples of relational patterns
            
            """);
    }

    public static void TraditionalRelationalMatching()
    {
        PrintHeading("Traditional Relational Matching");

        Patient patient = new()
        {
            Id = 1,
            Name = "John Doe",
            Age = 17,
            IsActive = true
        };

        Appointment appointment = new()
        {
            Id = 1,
            Status = AppointmentStatus.Completed,
            Patient = patient
        };

        if (appointment.Patient != null && appointment.Patient.Age < 18 && appointment.Status == AppointmentStatus.Completed)
        {
            Console.WriteLine($"Patient {appointment.Patient.Name} is a minor and has completed the appointment.");

        }
        else
        {
            Console.WriteLine($"Patient {appointment.Patient?.Name ?? "Unknown"} does not meet the criteria.");
        }
    }

    public static void RelationalPatternMatching()
    {
        PrintHeading("Relational Pattern Matching");
        Patient patient = new()
        {
            Id = 1,
            Name = "John Relation Doe",
            Age = 17,
            IsActive = true
        };
        Appointment appointment = new()
        {
            Id = 1,
            Status = AppointmentStatus.Completed,
            Patient = patient
        };

        if(appointment is
            {
                Status : AppointmentStatus.Completed,
                Patient: {
                    Age : < 18,
                    IsActive: true
                }
            })
        {
            Console.WriteLine($"Patient {appointment.Patient.Name} is a minor and has completed the appointment.");
        }
        
    }


    public static void SwitchExpressionRelationalPatternMatching()
    {
        PrintHeading("Switch Expression Relational Pattern Matching");
        Patient patient = new()
        {
            Id = 1,
            Name = "John Switch Doe",
            Age = 20,
            IsActive = true
        };
        Appointment appointment = new()
        {
            Id = 1,
            Status = AppointmentStatus.Completed,
            Patient = patient
        };
        
        if(appointment is
            {
                Status : AppointmentStatus.Completed
            })
        {
            var message = appointment.Patient.Age switch
            {
                < 18 => $"Patient {appointment.Patient.Name} is a minor and has completed the appointment.",
                > 18 => $"Patient {appointment.Patient.Name} is an adult and has completed the appointment.",
                _ => "Patient age is unknown."
            };
            Console.WriteLine(message); 
        }
    }

    private static void PrintHeading(string heading)
    {
        Console.WriteLine();
        Console.WriteLine(new string('-', 70));
        Console.WriteLine(heading);
        Console.WriteLine(new string('-', 70));
        Console.WriteLine();
    }
}
