using System;

public class BankAccount
{
    public string AccountNumber { get; set; }
    public string HolderName { get; set; }
    public decimal Balance { get; private set; }
    public BankAccount(string accountNumber, string holderName, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        HolderName = holderName;
        Balance = initialBalance >= 0 ? initialBalance : 0;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"Successfully deposited: {amount:C}. New Balance: {Balance:C}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be positive.");
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive.");
        }
        else if (amount > Balance)
        {
            Console.WriteLine("Insufficient balance for this withdrawal.");
        }
        else
        {
            Balance -= amount;
            Console.WriteLine($"Successfully withdrew: {amount:C}. Remaining Balance: {Balance:C}");
        }
    }

    public void DisplayDetails()
    {
        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Account Number : {AccountNumber}");
        Console.WriteLine($"Holder Name    : {HolderName}");
        Console.WriteLine($"Current Balance: {Balance:C}");
        Console.WriteLine("----------------------------------");
    }
}

class Program2
{
    static void Main2()
    {
        BankAccount myAccount = new BankAccount("ACC987654", "Rahul Sharma", 10000.00m);

        myAccount.DisplayDetails();

        myAccount.Deposit(2500.50m);
        myAccount.Withdraw(4000.00m);
        myAccount.Withdraw(15000.00m); 

        myAccount.DisplayDetails();
    }
}