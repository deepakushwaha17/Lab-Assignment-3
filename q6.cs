using System;

public partial class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double BaseSalary { get; set; }
}

public partial class Employee
{
    public double CalculateSalary(double bonus, double deductions)
    {
        return BaseSalary + bonus - deductions;
    }
}

class Program
{
    static void Main()
    {
        Employee emp = new Employee { Id = 101, Name = "Alice", BaseSalary = 50000 };
        double totalSalary = emp.CalculateSalary(5000, 2000);
        Console.WriteLine($"Employee: {emp.Name}, Salary: {totalSalary}");
    }
}
