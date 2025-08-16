public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

interface ItransactionProcessor
{
    void ProcessTransaction(Transaction transaction);
}

public class BankTransferProcessor : ItransactionProcessor
{
    public void ProcessTransaction(Transaction transaction)
    {
        Console.WriteLine($"Processing a {transaction.Category} transaction of amount {transaction.Amount}");
    }
}

public class MobileMoneyProcessor : ItransactionProcessor
{
    public void ProcessTransaction(Transaction transaction)
    {
        Console.WriteLine($"Processing a {transaction.Category} transaction of amount {transaction.Amount}");
    }
}

public class CryptoWalletProcessor : ItransactionProcessor
{
    public void ProcessTransaction(Transaction transaction)
    {
        Console.WriteLine($"Processing a {transaction.Category} transaction of amount {transaction.Amount}");
    }
}

public class Account
{
    public string AccountNumber { get; set; }
    public decimal Balance { get; protected set; }

    public Account(string accountNumber, decimal initialBalance)
    {
        this.AccountNumber = accountNumber;
        this.Balance = initialBalance;
    }

    public virtual void ApplyTransaction(Transaction transaction)
    {
        Balance -= transaction.Amount;
    }
}

public sealed class SavingsAccount : Account
{
    public SavingsAccount(string accountNumber, decimal initialBalance)
        : base(accountNumber, initialBalance)
    {
    }

    public override void ApplyTransaction(Transaction transaction)
    {
        if (transaction.Amount > Balance)
        {
            Console.WriteLine("Insufficient funds");
        }
        else
        {
            Balance -= transaction.Amount;
            Console.WriteLine($"Your new balance is {Balance}");
        }
    }
}


public class FinanceApp
{
    List<Transaction> _transactions = new List<Transaction>();

    public void Run()
    {
        SavingsAccount savingsAccount = new SavingsAccount("123456789", 1000.00m);
        Transaction transaction1 = new Transaction(1, DateTime.Now, 100.00m, "Groceries");
        Transaction transaction2 = new Transaction(2, DateTime.Now, 200.00m, "Utilities");
        Transaction transaction3 = new Transaction(3, DateTime.Now, 300.00m, "Enternainment");

        MobileMoneyProcessor mobileMoneyProcessor = new MobileMoneyProcessor();
        BankTransferProcessor bankTransferProcessor = new BankTransferProcessor();
        CryptoWalletProcessor cryptoWalletProcessor = new CryptoWalletProcessor();

        mobileMoneyProcessor.ProcessTransaction(transaction1);
        bankTransferProcessor.ProcessTransaction(transaction2);
        cryptoWalletProcessor.ProcessTransaction(transaction3);

        savingsAccount.ApplyTransaction(transaction1);
        savingsAccount.ApplyTransaction(transaction2);
        savingsAccount.ApplyTransaction(transaction3);

        _transactions.Add(transaction1);
        _transactions.Add(transaction2);
        _transactions.Add(transaction3);
    }
}

class Program
{
    static void Main(string[] args)
    {
        FinanceApp app = new FinanceApp();
        app.Run();
    }
}