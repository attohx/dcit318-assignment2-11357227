using System;

// 1. Define the abstract base class 'Shape'
public abstract class Shape
{
    // Define an abstract method. This method does not have a body
    // and must be implemented by any non-abstract derived class.
    public abstract double GetArea();
}

// 2. Create the derived class 'Circle'
public class Circle : Shape
{
    public double Radius { get; set; }

    // Constructor for the Circle class
    public Circle(double radius)
    {
        Radius = radius;
    }

    // Implement the abstract GetArea() method for a circle.
    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}

// 3. Create the derived class 'Rectangle'
public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    // Constructor for the Rectangle class
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    // Implement the abstract GetArea() method for a rectangle.
    public override double GetArea()
    {
        return Width * Height;
    }
}

public class Program
{
    // 4. The Main method, where the program execution begins.
    public static void Main(string[] args)
    {
        // Create an instance of the Circle class.
        Circle myCircle = new Circle(5);

        // Create an instance of the Rectangle class.
        Rectangle myRectangle = new Rectangle(4, 6);

        Console.WriteLine("Calculating areas of different shapes:");

        // Display the area of the circle.
        // The GetArea() method from the Circle class is called.
        Console.WriteLine($"Area of the circle: {myCircle.GetArea():F2}");

        // Display the area of the rectangle.
        // The GetArea() method from the Rectangle class is called.
        Console.WriteLine($"Area of the rectangle: {myRectangle.GetArea():F2}");
    }
}
