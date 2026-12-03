using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine();
        // Make a new assignement using our blueprint
        Assignment a1 = new Assignment("Samuel Bennett", "Multiplication");

        // Print the summary to the screen
        Console.WriteLine(a1.GetSummary());

        Console.WriteLine();

        // Test 2: Math Assignment
        MathAssignment a2 = new MathAssignment("Roberto Rodriguez", "Fractions", "7.3", "8-19");
        Console.WriteLine(a2.GetSummary());
        Console.WriteLine(a2.GetHomeworkList());

         Console.WriteLine();

        //3. Test Writing Assignment
        WritingAssignment a3 = new WritingAssignment("Mary Waters", "European History", "The causes of the World War II");
        Console.WriteLine(a3.GetSummary());
        Console.WriteLine(a3.GetWritingInformation());
    }
}