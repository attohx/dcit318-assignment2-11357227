using System;

// 1. Define the base class 'Animal'
public class Animal
{
    // Define a virtual method that can be overridden by derived classes.
    public virtual void MakeSound()
    {
        Console.WriteLine("Some basic sound");
    }
}

// 2. Create the derived class 'Dog'
public class Dog : Animal
{
    // Override the base class method with a new implementation.
    public override void MakeSound()
    {
        Console.WriteLine("Bark");
    }
}

// 3. Create the derived class 'Cat'
public class Cat : Animal
{
    // Override the base class method with another new implementation.
    public override void MakeSound()
    {
        Console.WriteLine("Meow");
    }
}

public class Program
{
    // 4. The Main method, where the program execution begins.
    public static void Main(string[] args)
    {
        // Create an instance of the base class.
        Animal myAnimal = new Animal();

        // Create an instance of the derived Dog class.
        Animal myDog = new Dog();

        // Create an instance of the derived Cat class.
        Animal myCat = new Cat();

        Console.WriteLine("Calling MakeSound() on each instance:");

        // Call the MakeSound method on each object.
        // The correct version of the method is called for each object type.
        myAnimal.MakeSound(); // Output: Some generic sound
        myDog.MakeSound();    // Output: Bark
        myCat.MakeSound();    // Output: Meow
    }
}

