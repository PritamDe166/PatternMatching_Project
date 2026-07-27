
using Pattern_matching.Domain.Enums;
using Pattern_matching.Domain.Models;
using Pattern_matching.TestData;
using System.Net.NetworkInformation;
using System.Transactions;

namespace Pattern_matching.Lessons;

public class Lesson06_LogicalPattern
{
    // Reuse common test data from SampleData

    public static void Run()
    {
        Introduction();
        TraditionalLogicalMatching();
        LogicalPatternMatchingUsingANDandOR();
        LogicalPatternMatchingUsingNOTandORusingParanthesis();
        SwitchExpressionsLogicalPatternMatching();
    }
    public static void Introduction()
    {
        PrintHeading("Lesson 06 - Logical Patterns");
        Console.WriteLine("""
            In this lesson, we'll learn:
            
            - What are logical patterns
            - How to use logical patterns in switch statements
            - How to use logical patterns in if statements
            - Real-world examples of logical patterns
            
            """);
    }

    private static void TraditionalLogicalMatching()
    {
        PrintHeading("Traditional Logical Matching");

        var appointment = SampleData.Appointment01;
        if (appointment.Patient != null
            && appointment.Status == AppointmentStatus.Completed
            && appointment.Patient.Age >= 13
            && appointment.Patient.Age < 18)
        {
            Console.WriteLine("Patient is a teenager.");
        }
    }

    private static void LogicalPatternMatchingUsingANDandOR()
    {
        PrintHeading("Logical Pattern Matching");

        var appointment = SampleData.Appointment02;

        if(appointment is
            {
                Status: AppointmentStatus.Completed or AppointmentStatus.Rescheduled,
                Patient :
                {
                    Age : >= 18 and < 60,
                    IsActive : true
                }
            })
        {
            Console.WriteLine($"No open appointment today for {appointment.Patient.Name}, with age {appointment.Patient.Age}. Patient is an adult and active.");
        }
    }

    private static void LogicalPatternMatchingUsingNOTandORusingParanthesis()
    {
        PrintHeading("Logical Pattern Matching using NOT and OR with Parenthesis");
        var appointment = SampleData.Appointment03;
        
        if(appointment is
            {
                Status : AppointmentStatus.Completed or AppointmentStatus.Rescheduled,
                Patient :
                {
                    Age : not (>13 and <60),
                    IsActive : true
                }
            })
        {
            Console.WriteLine($"No open appointment today for {appointment.Patient.Name}, with age {appointment.Patient.Age}. Patient needs extra care as they are pediatric/senior");
        }
    }

    private static void SwitchExpressionsLogicalPatternMatching()
    {
        PrintHeading("Switch Expression Logical Pattern Matching");
        var appointment = SampleData.Appointment03;

        var message = appointment.Patient switch
        {
            { Age: < 13, IsActive: true } => $"Patient {appointment.Patient.Name} is a pediatric patient and active. Age: {appointment.Patient.Age}.",
            { Age: >= 13 and < 18, IsActive: true } => $"Patient {appointment.Patient.Name} is a teenager and active. Age: {appointment.Patient.Age}.",
            { Age: >= 18 and < 60, IsActive: true } => $"Patient {appointment.Patient.Name} is an adult and active. Age: {appointment.Patient.Age}.",
            { Age: >= 60 and <= 90, IsActive: true } => $"Patient {appointment.Patient.Name} is a senior and active. Age: {appointment.Patient.Age}.",
            { Age: > 90, IsActive: false } => $"Patient {appointment.Patient.Name} is a super senior and deseased. Age: {appointment.Patient.Age}.",
            _ => $"Patient {appointment?.Patient?.Name} is not active. Age: {appointment?.Patient?.Age}.",
        };

        Console.WriteLine(message);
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
