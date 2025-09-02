using System;
class BankAccount{
  public int accountNumber;
  public string accountHolderName;
  public double balance;

  public BankAccount(int a, string n, double b){
    accountNumber = a;
    accountHolderName = n;
    balance = b;
  }
  public void deposit(double amount){
    if(amount > 0){
      balance += amount;
      Console.WriteLine("Deposited: " + amount);
    }
    else{
      Console.WriteLine("Invalid amount");
    }
  }
  public void withdraw(double amount){
    if(amount > 0 && amount <= balance){
      balance -= amount;
      Console.WriteLine("Withdrawn: " + amount);
    }
    else{
      Console.WriteLine("Invalid amount or insufficient balance");
    }
  }
  public void display(){
    Console.WriteLine("Account details");
    Console.WriteLine("Account Number: " + accountNumber);
    Console.WriteLine("Account Holder Name: " + accountHolderName);
    Console.WriteLine("Balance: " + balance);
  }
}
class Program{
  public static void Main(string[] args){
    BankAccount b1 = new BankAccount(12345, "Mahi", 10000);
    b1.display();
    b1.deposit(5000);
    b1.display();
    b1.withdraw(2000);
    b1.display();
  }
}