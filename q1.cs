using System;

class Employee
{
    public string name;
    public int age;
    public double salary;

    public Employee(string n, int a, double s)
    {
        name = n;
        age = a;
        salary = s;
    }

    public void display()
    {
        Console.WriteLine("Employee details");
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Salary: " + salary);
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Employee e1 = new Employee("Mahi", 22, 50000);
        e1.display();
    }
}
