
using Pattern_matching.Domain.Enums;
using Pattern_matching.Domain.Models;

namespace Pattern_matching.Lessons;

public class Lesson04_PropertyPatterns
{
    public static void Run()
    {
        Introduction();
        TraditionalPropertyMatching();
        PropertyPatternMatching();
        NullSafetyWithIfElse();
        NullSafetyWithPropertyPattern();
        HospitalStaffExample();
    }

    public static void Introduction()
    {
        PrintHeading("Lesson 04 - Property Patterns");
        Console.WriteLine("""
            In this lesson, we'll learn:
            
            - What are property patterns
            - How to use property patterns in switch statements
            - How to use property patterns in if statements
            - Real-world examples of property patterns
            
            """);
    }

    public static void TraditionalPropertyMatching()
    {
        PrintHeading("Traditional Property Matching");

        //Patient Instance
        Patient patient = new()
        {
            Id = 1,
            Name = "John Doe",
            Age = 17,
            IsActive = true
        };

        // Appointment Instance
        Appointment appointment = new()
        {
            Id = 1,
            Status = AppointmentStatus.Completed,
            Patient = patient
        };

        if (patient is not null && appointment.Status == AppointmentStatus.Completed && patient.Age <= 18)
        {
            Console.WriteLine("Appointment is completed for a pediatric patient");
        }
    }

    public static void PropertyPatternMatching()
    {
        PrintHeading("Property Pattern Matching");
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

        if (appointment is
            {
                Status : AppointmentStatus.Completed,
                Patient :
                {
                    Age : < 18,
                    IsActive : true
                }
            })
        {
            Console.WriteLine("Appointment completed for a Pediatric patient");            
        }
    }

    public static void NullSafetyWithIfElse()
    {
        PrintHeading("Null Safety With if else");
        Patient? patient = null;
        Appointment appointment = new()
        {
            Id = 1,
            Status = AppointmentStatus.Completed,
            Patient = patient
        };

        //With this , we have to check for null explicitly, and if the Patient property is null, the else block will be executed.
        if (appointment.Patient is not null && appointment.Patient.Age < 18 &&  appointment.Status == AppointmentStatus.Completed)
        {
            Console.WriteLine("Appointment is completed for pediatric patient");
        }
        else
        {
            Console.WriteLine("Appointment is not completed for pediatric patient");
        }
    }


    public static void NullSafetyWithPropertyPattern()
    {
        PrintHeading("Null Safety With Property Pattern");
        Patient? patient = null;
        Appointment appointment = new()
        {
            Id = 1,
            Status = AppointmentStatus.Completed,
            Patient = patient
        };


        //With this, the null check is done automatically, and we don't have to check for null explicitly.
        //If the Patient property is null, the pattern will not match, and the else block will be executed.
        if (appointment is
            {
                Status: AppointmentStatus.Completed,
                Patient:
                {
                    Age: < 18,
                    IsActive: true
                }
            })
        {
            Console.WriteLine("Appointment is completed for pediatric patient");

        }
        else
        {
            Console.WriteLine("Appointment is not completed for pediatric patient");
        }
    }

    public static void HospitalStaffExample()
    {
        PrintHeading("Hospital Staff Example");
        HospitalStaff staff = new Cardiologist
        {
            StaffId = 3,
            Name = "Dr. Adams",
            Specialty = "Cardiology",
            YearsOfCardiologyExperience = 10
        };

        if(staff is Doctor
            {
                Specialty: "Cardiology",
            } doctor)
        {
            Console.WriteLine($"Doctor {doctor.Name} is a Cardiologist.");
        }
        else
        {
            Console.WriteLine($"Staff {staff.Name} is not a Cardiologist.");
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
