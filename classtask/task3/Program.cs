BankAccount acc = new BankAccount("123456", "Ali", 1000);

acc.PrintStatement();

Console.WriteLine();

acc.TopUp(500);
acc.Withdraw(300);

Console.WriteLine();

acc.PrintStatement();



public class BankAccount
{
    public string AccountNumber { get; set; }
    public string Owner { get; set; }
    private decimal balance;


    public BankAccount(string accountNumber, string owner, decimal Balance)
    {
        AccountNumber = accountNumber;
        Owner = owner;
        balance = Balance;
    }


    public void TopUp(decimal cnt)
    {
        if (cnt <= 0)
        {
            Console.WriteLine("Amount must be greater than 0");
            return;
        }

        balance += cnt;
        Console.WriteLine($"Account topped up by {cnt}");
    }


    public void Withdraw(decimal cnt)
    {
        if (cnt <= 0)
        {
            Console.WriteLine("Amount must be greater than 0");
            return;
        }

        if (cnt > balance)
        {
            Console.WriteLine("Insufficient funds");
            return;
        }

        balance -= cnt;
        Console.WriteLine($"Withdrawn {cnt}");
    }


    public void PrintStatement()
    {
        Console.WriteLine("=== Bank Account Statement ===");
        Console.WriteLine($"Owner: {Owner}");
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Balance: {balance}");
    }
}



