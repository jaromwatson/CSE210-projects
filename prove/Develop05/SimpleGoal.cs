using System.Configuration.Assemblies;
using System.Drawing;
using System.Runtime.CompilerServices;

public class SimpleGoal : Goal
{

    public SimpleGoal()
    {
    }
    public SimpleGoal(string name, string desc, int points, Boolean x) : base(name, desc, points, x)
    {
        _name = name;
        _description = desc;
        _GotPoints = points;
        _isComplete = x;
    }

    public override void CreateNewGoal()
    {
        Console.Write("What is the name of your Goal? ");
        SetName(Console.ReadLine());
        Console.WriteLine();

        Console.Write("What is a short description of your goal? ");
        SetDesc(Console.ReadLine());
        Console.WriteLine();

        Console.Write("What is the amount of points associtated with this goal? ");
        SetPoints(int.Parse(Console.ReadLine()));
        Console.WriteLine();
    }

    public override void GoalCompleted()
    {
        _isComplete = true;
        _GotPoints = _GotPoints + _points;

    }

    public override string GetSaveString()
    {
        return $"SimpleGoal|{_name}|{_description}|{_points}|{_GotPoints}|{_isComplete}";
    }
    











}