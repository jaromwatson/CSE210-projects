public class Reflection : Base
{
    

    private List<string> _listOfPrompts = new();
    private List<string> _listOfQuestions = new();



    protected override void DoExersize()
    {
        if(_listOfPrompts.Count == 0)
        {
            _listOfPrompts.Add("Think of a time when you overcame a fear.");
            _listOfPrompts.Add("Think of a time when you learned something from a mistake.");
            _listOfPrompts.Add("Think of a time when you made someone smile.");
            _listOfPrompts.Add("Think of a time when you stayed strong during a hard moment.");
        }

        if(_listOfQuestions.Count == 0)
        {
            _listOfQuestions.Add("Why did this moment stand out to you?");
            _listOfQuestions.Add("Have you been in a situation like this before?");
            _listOfQuestions.Add("What was going through your mind at the beginning?");
            _listOfQuestions.Add("How did you feel once it was over?");
            _listOfQuestions.Add("What helped you push through when it got hard?");
            _listOfQuestions.Add("What part of this experience are you most proud of?");
            _listOfQuestions.Add("What lesson from this could help you in other areas of life?");
            _listOfQuestions.Add("What did this show you about your strengths?");
            _listOfQuestions.Add("How can you carry this experience with you going forward?");
            _listOfQuestions.Add("Who else was affected by what you did?");
            _listOfQuestions.Add("What would you do differently if it happened again?");
        }

        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"---{_listOfPrompts[random.Next(_listOfPrompts.Count())]}--- ");
        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press enter to continue.");
        Console.ReadLine();

        Console.WriteLine("Now ponder on each of the following questions as they related to this experience");
        Console.Write("You may begin in: ");
        NumberTimer(5);
        Console.Clear();

        for(int i = 0; i < 2; i++)
        {
            Console.Write($"{_listOfQuestions[random.Next(_listOfQuestions.Count())]}");
            Animation(9);
            Console.WriteLine();
            Console.Write($"{_listOfQuestions[random.Next(_listOfQuestions.Count())]}");
            Animation(9);
            Console.WriteLine();
        }
        Console.WriteLine();

    }

}