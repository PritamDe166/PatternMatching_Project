
namespace Pattern_matching.Lessons;

public class Lesson07_ListPatterns
{
    private static readonly int[] _numList = [1, 2, 3, 4, 5];
    public static void Run()
    {
        Introduction();
        ListPatternMatchingExamples01();
    }

    private static void Introduction()
    {
        PrintHeading("Lesson 07 - List Patterns");
        Console.WriteLine("""
            In this lesson, we'll learn:
            
            - What are list patterns
            - How to use list patterns in switch statements
            - How to use list patterns in if statements
            - Real-world examples of list patterns
            
            """);
    }

    private static void ListPatternMatchingExamples01()
    {
        PrintHeading("List Pattern Matching Example 01");

        //Example 01: Check if the list contains the numbers 1 through 5
        if (_numList is [1, 2, 3, 4, 5])
        {
            Console.WriteLine("The list contains the numbers 1 through 5.");
        }

        //Example 02: Check if the list starts with the number 1
        if (_numList is [1,..])
        {
            Console.WriteLine("The list starts with 1.");
        }

        //Example 03: Check if the list ends with the number 5
        if(_numList is [.., 5])
        {
            Console.WriteLine("The list ends with 5.");
        }

        //Example 04: Check if the list starts with the number 1 and ends with the number 5
        if (_numList is [1,..,5])
        {
            Console.WriteLine("The list starts with 1 and ends with 5.");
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
