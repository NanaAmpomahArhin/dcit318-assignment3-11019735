using System;
using System.Collections.Generic;


public class FinanceApp
{
    private List<Transaction> _transactions = new List<Transaction>();

    public void Run()
    {
    
        var account = new SavingsAccount("ACC12345", 1000m);

    
        var t1 = new Transaction(1, DateTime.Now, 150m, "Groceries");
        var t2 = new Transaction(2, DateTime.Now, 300m, "Utilities");
        var t3 = new Transaction(3, DateTime.Now, 700m, "Entertainment");

        
        ITransactionProcessor mobileMoney = new MobileMoneyProcessor();
        ITransactionProcessor bankTransfer = new BankTransferProcessor();
        ITransactionProcessor cryptoWallet = new CryptoWalletProcessor();

        mobileMoney.Process(t1);
        bankTransfer.Process(t2);
        cryptoWallet.Process(t3);

        
        account.ApplyTransaction(t1);
        account.ApplyTransaction(t2);
        account.ApplyTransaction(t3);

        
        _transactions.Add(t1);
        _transactions.Add(t2);
        _transactions.Add(t3);
    }
}


public class Program
{
    public static void Main()
    {
        var app = new FinanceApp();
        app.Run();
    }
}
