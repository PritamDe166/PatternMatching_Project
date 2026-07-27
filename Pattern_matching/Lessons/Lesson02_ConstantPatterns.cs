
using Pattern_matching.Domain.Enums;
using Pattern_matching.Domain.Models;
using System.Globalization;

namespace Pattern_matching.Lessons;

public class Lesson02_ConstantPatterns
{
    public static void Run()
    {
        Introduction();
        PrimitiveValueMatching();
        EnumMatching();
        NullMatching();
    }

    public static void Introduction()
    {
        PrintHeading("Lesson 02 - Constant Patterns");
        Console.WriteLine("""
            In this lesson, we'll learn:
            
            - What are constant patterns
            - How to use constant patterns in switch statements
            - How to use constant patterns in if statements
            - Real-world examples of constant patterns
            
            """);
    }

    public static void PrimitiveValueMatching()
    {
        PrintHeading("Primitive Value Matching");
        Patient pat = new()
        {
            Id = 1,
            Name = "John Doe",
            Age = 18
        };

        
        if(pat.Age == 18)
        {
            Console.WriteLine("Patient is not a child.");
        }
        
        if(pat.Age is 18)
        {
            Console.WriteLine("Patient is 18 years old.");
        }


        string role = "Admin";

        if(role == "Admin")
        {
            Console.WriteLine("User has Role = Admin.");
        }

        if(role is "Admin")
        {
            Console.WriteLine("User is an Admin.");
        }
    }

    public static void EnumMatching()
    {
        PrintHeading("Enum Matching");
        var patient = new Patient
        {
            Id = 1,
            Name = "John Doe",
            Age = 18
        };

        var appt = new Appointment
        {
            Id = 2,
            Status = AppointmentStatus.Scheduled,
            Patient = patient
        };

        if(appt.Status == AppointmentStatus.Scheduled)
        {
            Console.WriteLine("Appointment status = scheduled.");
        }

        if(appt.Status is AppointmentStatus.Scheduled)
        {
            Console.WriteLine("Appointment status is scheduled.");
        }
    }

    public static void NullMatching()
    {
        PrintHeading("Null Matching");
        Patient? patient = null;
        
        if(patient == null)
        {
            Console.WriteLine("Patient = null.");
        }

        if(patient is null)
        {
            Console.WriteLine("Patient is null.");
        }


        patient = new Patient{
            Id = 1,
            Name = "John Doe",
            Age = 18
        };

        if(patient != null) 
        { 
            Console.WriteLine("Patient != null.");
        }

        if(patient is not null)
        {
            Console.WriteLine("Patient is not null.");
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
