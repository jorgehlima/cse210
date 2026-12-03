using System;

public class Square : Shape
{
    // Member variable
    private double _side;

    // Constructor
    public Square(string color, double side) : base(color)
    {
        _side = side;
    }

    // Override base class
    public override double GetArea()
    {
        return _side * _side;
    }
}