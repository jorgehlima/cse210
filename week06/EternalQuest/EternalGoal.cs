
using System;

public class EternalGoal : Goal
{
    // Constructor
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    // Record an accomplishment
    public override int RecordEvent()
    {
        return GetPoints();
    }

    // Return the completion status
    public override bool IsComplete()
    {
        return false;
    }

    // Return the goal data for saving
    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{GetShortName()},{GetDescription()},{GetPoints()}";
    }
}
