public class Listening : Base
{
    

    private List<string> _listOfPrompts = new();
    private int x = 0;


    protected override void DoExersize()
    {
        if(_listOfPrompts.Count == 0)
        {
            _listOfPrompts.Add("Who are people in your life that you're grateful for?");
            _listOfPrompts.Add("What are some of your greatest personal strengths?");
            _listOfPrompts.Add("Who have you helped or encouraged this week?");
            _listOfPrompts.Add("When have you felt peace or inspiration recently?");
            _listOfPrompts.Add("Who are some people you look up to?");
            _listOfPrompts.Add("What are some small things that made you happy this month?");
        }

        Console.Clear();
        Console.WriteLine("List as many responses to the following prompt:");
        Console.WriteLine($"--- {_listOfPrompts[random.Next(_listOfPrompts.Count())]} ---");
        Console.Write("You may being in: ");
        NumberTimer(5);
        Console.WriteLine();

        while(DateTime.Now < endTime)
        {
            Console.ReadLine();
            x++;
        }
        Console.WriteLine($"You've Listed {x} items");
        Thread.Sleep(2000);
        x = 0;







    }


}