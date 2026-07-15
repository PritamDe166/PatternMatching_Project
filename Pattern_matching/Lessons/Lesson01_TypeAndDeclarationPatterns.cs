
using Pattern_matching.Domain.Models;

namespace Pattern_matching.Lessons;

public class Lesson01_TypeAndDeclarationPatterns
{
    public static void Run()
    {
        Introduction();
        CompileTimeVsRuntimeType();
        TraditionalTypeChecking();
        TypeAndDeclarationPatterns();
        InheritanceAndPatternMatching();
        RealWorldExamples();
    }
    public static void Introduction()
    {
        PrintHeading("Lesson 01 - Type and Declaration Patterns");

        Console.WriteLine("""
            In this lesson, we'll learn:

            - Compile-time type vs Runtime type
            - Traditional type checking approaches
            - Type and Declaration patterns
            - Safe casting
            - Pattern matching with inheritance
            - Real-world use cases

            """);
    }

    private static void CompileTimeVsRuntimeType()
    {
        PrintHeading("Compile-Time Type vs Runtime Type");

        HospitalStaff staff = new Doctor
        {
            StaffId = 1,
            Name = "Dr. Smith",
            Specialty = "Cardiology"
        };

        Console.WriteLine("Compile-time type: Hospital");
        Console.WriteLine("Runtime type: " + staff.GetType());
    }

    public static void TraditionalTypeChecking()
    {
        PrintHeading("Traditional Type Checking");
        HospitalStaff staff = new Doctor
        {
            StaffId = 1,
            Name = "Dr. Smith",
            Specialty = "Cardiology"
        };

        if (staff.GetType() == typeof(Doctor)) 
        { 
            var doctor = (Doctor)staff; 
            Console.WriteLine("Doctor speciality: " + doctor.Specialty);
        }
    }

    public static void TypeAndDeclarationPatterns()
    {
        PrintHeading("Type And Declaration Pattern");

        HospitalStaff staff = new Nurse
        {
            StaffId = 2,
            Name = "Nurse Johnson",
            YearsOfExperience = 5
        };

        if(staff is Nurse nurse)
        {
            Console.WriteLine($"Nurse Details: Name: {nurse.Name}, Years of experience: {nurse.YearsOfExperience}");
        }
    }

    public static void InheritanceAndPatternMatching()
    {
        PrintHeading("Inheritance and Pattern Matching");

        HospitalStaff staff = new Cardiologist
        {
            StaffId = 3,
            Name = "Dr. Adams",
            Specialty = "Cardiology",
            YearsOfCardiologyExperience = 10
        };

        Console.WriteLine(staff.GetType() == typeof(Doctor));

        Console.WriteLine(staff is Doctor doctor);
    }

    public static void RealWorldExamples()
    {
        PrintHeading("Real World Examples");

        ExceptionHandlingExamples(new ArgumentNullException("Parameter cannot be null"));
        
    }

    public static void ExceptionHandlingExamples(Exception ex)
    {
        if(ex is ArgumentNullException argEx)
        {
            Console.WriteLine($"ArgumentNullException: {argEx.Message}");
        }
        else if (ex is InvalidOperationException invOpEx)
        {
            Console.WriteLine($"InvalidOperationException: {invOpEx.Message}");
        }
        else
        {
            Console.WriteLine($"General Exception: {ex.Message}");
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
