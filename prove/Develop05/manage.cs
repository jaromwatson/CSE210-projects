using System.Formats.Asn1;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

public class Manage
{
    private int _totalPoints;
    private List<Goal> _goalList = new List<Goal>();


    public List<Goal> GetGoalList()
    {
        return _goalList;
    }









    
    public int menu()
    {
        
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine($"You Have {_totalPoints} points.");
        Console.WriteLine();
        Console.WriteLine("Menu Options:");
        Console.WriteLine(  "1. Create New Goal");
        Console.WriteLine(  "2. List Goals");
        Console.WriteLine(  "3. Save Goals");
        Console.WriteLine(  "4. Load Goals");
        Console.WriteLine(  "5. Record Event");
        Console.WriteLine(  "6. Quit");
        Console.Write("Select a choice from the menu: ");

        return int.Parse(Console.ReadLine());
    }

    public void CraeteNewGoal()
    {
        int choice;


        Console.Clear();
        Console.WriteLine("The Types of Goals are:");
        Console.WriteLine(" 1. Simple Goal");
        Console.WriteLine(" 2. Eternal Goal");
        Console.WriteLine(" 3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        choice = int.Parse(Console.ReadLine());
        
        if (choice == 1)
        {
            SimpleGoal x = new SimpleGoal();
            x.CreateNewGoal();
            _goalList.Add(x);
        }

        if (choice == 2)
        {
            EternalGoal x = new EternalGoal();
            x.CreateNewGoal();
            _goalList.Add(x);
        }

        if (choice == 3)
        {
            ChecklistGoal x = new ChecklistGoal();
            x.CreateNewGoal();
            _goalList.Add(x);
        }





    }

    public void RecordGoal()
    {
        Console.Clear();
        Console.WriteLine("The Goals Are:");
        int i = 1;
        foreach (Goal x in _goalList)
        {
            Console.WriteLine($"{i}. {x.GetName()}");
            i++;
        }

        Console.Write("Which goal did you accomplish? ");
        int choice = int.Parse(Console.ReadLine());

        Goal goal = _goalList[choice - 1];

        if (goal.GetComplete() == true)
        {
            Console.WriteLine("That Goal is already comlete.");
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }
        else
        {
            int before = goal.GetPoints();
            goal.GoalCompleted();
            _totalPoints += goal.GetPoints() - before;
        }
    }

    public void ListGoals()
    {
        Console.Clear();
        Console.WriteLine("The Goals Are:");
        int i = 1;
        foreach (Goal x in _goalList)
        {
            Console.WriteLine($"{i}. {x.GetDisplayBox()} {x.GetName()} {x.GetDesc()} {x.GetProgress()}");
            i++;
        }


        Console.WriteLine();
        Console.Write("Press Enter to continue.");
        Console.ReadLine();




    }

    public void SaveGoalList()
    {
        Console.Write("What is the filename? ");
        string filename = Console.ReadLine();

        using (StreamWriter write = new StreamWriter(filename))
        {
            write.WriteLine(_totalPoints);
            
            foreach(Goal x in _goalList)
            {
                write.WriteLine(x.GetSaveString());
            }

        }


    }
    
    public void LoadGoalist()
    {
        Console.Write("What is the filename? ");
        string filename = Console.ReadLine();

        string[] lines = File.ReadAllLines(filename);
        _totalPoints = int.Parse(lines[0]);

        _goalList.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            string type = parts[0];
            string name = parts[1];
            string desc = parts[2];
            int points = int.Parse(parts[3]);
            int gotPoints = int.Parse(parts[4]);
            bool isComplete = bool.Parse(parts[5]);

            if (type == "SimpleGoal")
            {
                SimpleGoal g = new SimpleGoal(name, desc, gotPoints, isComplete);
                g.SetPoints(points);
                _goalList.Add(g);
            }
            else if (type == "EternalGoal")
            {
                EternalGoal g = new EternalGoal(name, desc, gotPoints, isComplete);
                g.SetPoints(points);
                _goalList.Add(g);
            }
            else if (type == "ChecklistGoal")
            {
                int amountCompleted = int.Parse(parts[6]);
                int target = int.Parse(parts[7]);
                int bonus = int.Parse(parts[8]);

                ChecklistGoal g = new ChecklistGoal(name, desc, gotPoints, isComplete, amountCompleted, target, bonus);
                g.SetPoints(points);
                _goalList.Add(g);
            }


        }












    }





}