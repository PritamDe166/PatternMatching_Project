
using Pattern_matching.Domain.Enums;
using System.Net.NetworkInformation;

namespace Pattern_matching.Lessons;

public class Lesson03_SwitchExpressions
{
    public static void Run()
    {
        Introduction();
        SwitchExpressions();
    }

    public static void Introduction()
    {
        PrintHeading("Lesson 03 - Switch Expressions");
        Console.WriteLine("""
            In this lesson, we'll learn:
            
            - What are switch expressions
            - How to use switch expressions
            - How to use switch expressions with patterns
            - Real-world examples of switch expressions
            
            """);
    }

    public static void SwitchExpressions()
    {
        PrintHeading("Switch expressions");
        Console.WriteLine(TraditionalSolution(PaymentMethods.Upi));
        Console.WriteLine(SwitchExpressionSolution(PaymentMethods.Insurance));
    }

    public static string TraditionalSolution(PaymentMethods paymentMethods)
    {
        PrintHeading("Traditional solution");
        if(paymentMethods == PaymentMethods.Cash)
        {
            return "Cash";
        }
        else if (paymentMethods == PaymentMethods.CreditCard)
        {
            return "Credit Card";
        }
        else if (paymentMethods == PaymentMethods.Upi)
        {
            return "UPI";
        }
        else if (paymentMethods == PaymentMethods.Insurance)
        {
            return "Insurance";
        }
        else
        {
            return "Unknown";
        }
    }

    public static string SwitchExpressionSolution(PaymentMethods paymentMethod)
    {
        return paymentMethod switch
        {
            PaymentMethods.Cash => "Paid by Cash",
            PaymentMethods.CreditCard => "Paid by Credit Card",
            PaymentMethods.Upi => "Paid by UPI",
            PaymentMethods.Insurance => "Paid by Insurance",
            _ => "Unknown"
        };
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
