using System;

public abstract class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }

    public abstract void MakeSound();
}

public class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Woof Woof!");
    }
}

public class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Meow Meow!");
    }
}

class Program
{
    static void Main()
    {
        Animal dog = new Dog { Name = "Buddy", Age = 3 };
        Animal cat = new Cat { Name = "Kitty", Age = 2 };

        dog.MakeSound();
        cat.MakeSound();
    }
}
