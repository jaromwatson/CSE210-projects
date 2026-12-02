using System.Runtime.CompilerServices;

public abstract class Goal
{
    protected string _name;
    protected string _description;
    protected int _points;
    protected int _GotPoints;
    protected Boolean _isComplete = false;

    public Goal()
    {
    }
    
    public Goal(string name, string desc, int points, Boolean x)
    {
        _name = name;
        _description = desc;
        _GotPoints = points;
        _isComplete = x;
    }

    public string GetName()
    {
        return _name;
    }

    public void SetName(string name)
    {
        _name = name;
    }

    public string GetDesc()
    {
        return _description;
    }

    public void SetDesc(string desc)
    {
        _description = desc;
    }

    public int GetPoints()
    {
        return _GotPoints;
    }

    public void SetPoints(int points)
    {
        _points = points;
    }

    public Boolean GetComplete()
    {
        return _isComplete;
    }

    public void SetComplete(Boolean x)
    {
        _isComplete = x;
    }



    public abstract string GetSaveString();
    public abstract void CreateNewGoal();
    public abstract void GoalCompleted();

    public virtual string GetDisplayBox()
    {
        string box;
        if (_isComplete == true)
        {
            box = "[X]";
        }
        else
        {
            box = "[ ]";
        }
        return box;
    }

    public virtual string GetProgress()
    {
        return "";
    }



}