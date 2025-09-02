using System;

public class BankAccount
{
    public int AccountNumber { get; set; }
    public double Balance { get; set; }

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"Deposited: {amount}, New Balance: {Balance}");
    }

    public void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrew: {amount}, New Balance: {Balance}");
        }
        else
        {
            Console.WriteLine("Insufficient balance.");
        }
    }
}

public sealed class SavingsAccount : BankAccount
{
    public double CalculateInterest(double rate)
    {
        return Balance * rate / 100;
    }
}

class Program
{
    static void Main()
    {
        SavingsAccount acc = new SavingsAccount { AccountNumber = 12345, Balance = 10000 };
        acc.Deposit(2000);
        double interest = acc.CalculateInterest(5);
        Console.WriteLine($"Interest: {interest}");
    }
}
