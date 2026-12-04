
using System;

public abstract class Goal
{
    // Member variables
    private string _shortName;
    private string _description;
    private int _points;

    // Constructor
    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    // Return the goal name
    public string GetShortName()
    {
        return _shortName;
    }

    // Return the goal description
    protected string GetDescription()
    {
        return _description;
    }

    // Return the goal points
    protected int GetPoints()
    {
        return _points;
    }

    // Record an accomplishment and return earned points
    public abstract int RecordEvent();

    // Determine whether the goal is complete
    public abstract bool IsComplete();

    // Return the goal data for saving
    public abstract string GetStringRepresentation();

    // Return the formatted goal details
    public virtual string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";

        return $"{status} {_shortName} ({_description})";
    }
}
