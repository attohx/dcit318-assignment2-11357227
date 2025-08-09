using System;

// 1. Define the interface 'IMovable'
// Interfaces define a contract that classes can implement.
// They contain only the signatures of methods, properties, events, or indexers.
public interface IMovable
{
    void Move();
}

// 2. Create the class 'Car' that implements the IMovable interface
public class Car : IMovable
{
    // Implement the Move method as needed by the IMovable interface.
    public void Move()
    {
        Console.WriteLine("Car is moving");
    }
}

// 3. Create the class 'Bicycle' that implements the IMovable interface
public class Bicycle : IMovable
{
    // Implement the Move method as needed by the IMovable interface.
    public void Move()
    {
        Console.WriteLine("Bicycle is moving");
    }
}

public class Program
{
    // 4. The Main method, where the program execution begins.
    public static void Main(string[] args)
    {
        // Create an instance of the Car class.
        Car myCar = new Car();

        // Create an instance of the Bicycle class.
        Bicycle myBicycle = new Bicycle();

        Console.WriteLine("Calling the Move() method on each instance:");

        // Call the Move method on the Car instance.
        myCar.Move();

        // Call the Move method on the Bicycle instance.
        myBicycle.Move();
    }
}
