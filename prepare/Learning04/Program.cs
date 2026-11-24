using System;
using System.Linq.Expressions;

class Program
{
    static void Main(string[] args)
    {
        Assignment x = new Assignment("Samuel Bennett", "Multiplication");
        Console.WriteLine(x.GetSummary());

        MathAssignment y = new MathAssignment("Roberto Rodriguez", "Fractions", "7.3"
        , "8-19");
        Console.WriteLine(y.GetSummary());
        Console.WriteLine(y.GetHomeworkList());

        WritingAssignment z = new WritingAssignment("Mary Waters", "Eurpean History", "The Causes of World War II");
        Console.WriteLine(z.GetSummary());
        Console.WriteLine(z.GetWrittingInformation());



    }
}