using System.ComponentModel.Design;
using System.Net;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

public class Base
{
    protected static int _selection;
    protected List<string> _activityName = new List<string>();
    protected List<string> _activityDes = new List<string>();
    protected int _time;
    protected Random random = new Random();
    protected DateTime endTime;

    private List<string> _animation = new List<string>();

    

    public int menu()
    {
        Console.Clear();
        Console.WriteLine("Menu Options:");
        Console.WriteLine("1. Breathing Exersize");
        Console.WriteLine("2. Reflection Exersize");
        Console.WriteLine("3. Listing Exersize");
        Console.WriteLine("4. Quit");
        Console.WriteLine("Select a choice from the menu");
        _selection = int.Parse(Console.ReadLine());
        return _selection;

    }

    public void WelcomeMessage()
    {
        
        
        _activityName.Add("Breathing Exersize");
        _activityName.Add("Reflection Exersize");
        _activityName.Add("Listing Exersize");

        _activityDes.Add("This activity will help you relax by walking you through a breathing exersize. Clear your mind and focus on your breathing.");
        _activityDes.Add("This activity willhelp you reflect on times in your life when you have shown strenght and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.");
        _activityDes.Add("This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.");
            
        Console.Clear();
        Console.WriteLine($"Welcome to the {_activityName[_selection - 1]}");
        Console.WriteLine();
        Console.WriteLine($"{_activityDes[_selection - 1]}");
        Console.WriteLine();
        Console.Write("How long, in seconds, would you like for your session ");
        _time = int.Parse(Console.ReadLine());
        Console.Clear();
    }

    public void NumberTimer(int z)
    {

        DateTime endTime = DateTime.Now.AddSeconds(z);
        int j = z;
        List<int> numbers = Enumerable.Range(1, 100).ToList();

        while(DateTime.Now < endTime)
        {
            
            Console.Write(j);
            Thread.Sleep(1000);
            Console.Write("\b \b");

            j--;

            if(j >= 100)
            {
                j = 0;
            }

        }




    }

    public void Animation(int x)
    {
        if(_animation.Count == 0)
        {
            _animation.Add("|");
            _animation.Add("/");
            _animation.Add("-");
            _animation.Add("\\");
            _animation.Add("|");
            _animation.Add("/");
            _animation.Add("-");
            _animation.Add("\\");
        }

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(x);
        int i = 0;

        while(DateTime.Now < endTime)
        {
            string y = _animation[i];
            
            Console.Write(y);
            Thread.Sleep(250);
            Console.Write("\b \b");

            i++;

            if(i >= 8)
            {
                i = 0;
            }

        }



        



    }
    
    protected virtual void DoExersize()
    {
    }


    public virtual void Run()
    {
        WelcomeMessage();

        DateTime end = DateTime.Now.AddSeconds(_time);
        endTime = end;

        Console.Clear();
        Console.WriteLine("Get Ready...");
        Animation(5);
        Console.Clear();

        while(DateTime.Now < end)
        {
            DoExersize();
        }

        Console.WriteLine("Well Done");
        Animation(4);
        Console.WriteLine($"You have completeted {_time} seconds of the {_activityName[_selection - 1]}.");
        Animation(4);


    }






}