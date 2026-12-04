
using System;

public class ChecklistGoal : Goal
{
    // Member variables
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    // Constructor
    public ChecklistGoal(string name, string description,
        int points, int target, int bonus,
        int amountCompleted = 0)
        : base(name, description, points)
    {
        _amountCompleted = amountCompleted;
        _target = target;
        _bonus = bonus;
    }

    // Record an accomplishment
    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;

        if (IsComplete())
        {
            return GetPoints() + _bonus;
        }

        return GetPoints();
    }

    // Return the completion status
    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    // Return the formatted goal details
    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Currently completed: {_amountCompleted}/{_target}";
    }

    // Return the goal data for saving
    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetShortName()},{GetDescription()},{GetPoints()},{_bonus},{_target},{_amountCompleted}";
    }
}
