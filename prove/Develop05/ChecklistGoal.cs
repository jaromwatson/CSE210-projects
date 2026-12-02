public class ChecklistGoal : Goal
{
    private int _target;
    private int _bonus;
    private int _amountCompleted = 0;


    public ChecklistGoal()
    {
    }
    public ChecklistGoal(string name, string desc, int points, Boolean x, int amountCompleted, int target, int bonus) : base(name, desc, points, x)
    {
        _amountCompleted = amountCompleted;
        _target = target;
        _bonus = bonus;
    }

    public override string GetProgress()
    {
        return $"-- {_amountCompleted}/{_target}";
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

        Console.Write("How many times does this goal need to be completed for a bonus? ");
        _target = int.Parse(Console.ReadLine());
        Console.WriteLine();

        Console.Write("What is the bonus worth? ");
        _bonus = int.Parse(Console.ReadLine());
        Console.WriteLine();
    }
    

    public override void GoalCompleted()
    {
        _amountCompleted++;
        _GotPoints = _GotPoints + _points;
        if (_target == _amountCompleted)
        {
            _isComplete = true;
            _GotPoints = _GotPoints + _bonus;
        }

    }

    public override string GetSaveString()
    {
        return $"ChecklistGoal|{_name}|{_description}|{_points}|{_GotPoints}|{_isComplete}|{_amountCompleted}|{_target}|{_bonus}";
    }

    










}