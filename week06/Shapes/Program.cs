
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a Square object
        Square square = new Square("Red", 5);

        // Test the inherited GetColor() method
        Console.WriteLine($"Square color: {square.GetColor()}");

        // Test the GetArea() method
        Console.WriteLine($"Square area: {square.GetArea()}");

        Console.WriteLine();

        // Create a Rectangle object
        Rectangle rectangle = new Rectangle("Blue", 8, 4);

        // Test the inherited GetColor() method
        Console.WriteLine($"Rectangle color: {rectangle.GetColor()}");

        // Test the GetArea() method
        Console.WriteLine($"Rectangle area: {rectangle.GetArea()}");

        Console.WriteLine();

        // Create a Circle object
        Circle circle = new Circle("Green", 3);

        // Test the inherited GetColor() method
        Console.WriteLine($"Circle color: {circle.GetColor()}");

        // Test the GetArea() method
        Console.WriteLine($"Circle area: {circle.GetArea()}");

        // Create a list of Shape objects
        List<Shape> shapes = new List<Shape>();

        // Add shapes to list
        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);

        // number of shapes list
        Console.WriteLine();
        Console.WriteLine($"Total shapes: {shapes.Count}");

        Console.WriteLine();
        Console.WriteLine("Polymorphism Results:");

        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();

            Console.WriteLine($"Color: {color}, Area: {area:F2}");
        }
    }
}
