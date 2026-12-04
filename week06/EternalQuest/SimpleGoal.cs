
using System;

public class SimpleGoal : Goal
{
    // Member variable
    private bool _isComplete;

    // Constructor
    public SimpleGoal(string name, string description, int points,
        bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    // Record an accomplishment
    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return GetPoints();
        }

        return 0;
    }

    // Return the completion status
    public override bool IsComplete()
    {
        return _isComplete;
    }

    // Return the goal data for saving
    public override string GetStringRepresentation()
    {
        return $"SimpleGoal:{GetShortName()},{GetDescription()},{GetPoints()},{_isComplete}";
    }
}
