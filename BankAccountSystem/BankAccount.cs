using System.Collections.Generic;
using System.IO;

namespace BankAccountSystem
{
    internal class BankAccount
    {
        public int AccountNumber { get; set; }
        public string AccountHolder { get; set; }

        protected decimal Balance;

        protected List<string> Transactions = new List<string>();
        private readonly string transactionFile;

        public BankAccount(int accountNumber, string accountHolder, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            Balance = initialBalance;

            transactionFile = $"transactions_{accountNumber}.txt";
            LoadTransactions();
        }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
            Transactions.Add($"+ ₹{amount} deposited");
            Console.WriteLine($"₹{amount} deposited successfully.");
        }

        public virtual void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("❌ Insufficient balance.");
                return;
            }

            Balance -= amount;
            Transactions.Add($"- ₹{amount} withdrawn");
            Console.WriteLine($"₹{amount} withdrawn successfully.");
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Current Balance: ₹{Balance}");
        }

        public void ShowTransactions()
        {
            if (Transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            Console.WriteLine("=== Transaction History ===");
            foreach (var t in Transactions)
            {
                Console.WriteLine(t);
            }
        }

        internal void SaveTransaction(string message)
        {
            Transactions.Add(message);
            File.AppendAllText(transactionFile, message + Environment.NewLine);
        }

        private void LoadTransactions()
        {
            if (File.Exists(transactionFile))
            {
                Transactions = new List<string>(File.ReadAllLines(transactionFile));
            }
        }

        public decimal GetBalance()
        {
            return Balance;
        }
        //protected internal void SaveTransactions(string message)
        //{
        //    Transactions.Add(message);
        //    File.AppendAllText(transactionFile, message + Environment.NewLine);
        //}



    }
}
