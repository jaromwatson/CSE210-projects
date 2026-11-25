using System.IO.Compression;

public class Breathing : Base
{
    



    protected override void DoExersize()
    {
        
        Console.Write("Breath in...");
        NumberTimer(5);
        Console.WriteLine();
        Console.Write("Breath Out...");
        NumberTimer(5);
        Console.WriteLine();

    }


}