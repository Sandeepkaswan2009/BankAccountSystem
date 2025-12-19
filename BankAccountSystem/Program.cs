using System;
using System.Collections.Generic;

namespace BankAccountSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, BankAccount> accounts = new Dictionary<int, BankAccount>();
            BankAccount currentAccount = null;

            while (true)
            {
                Console.WriteLine("\n==== BANK ACCOUNT SYSTEM ====");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Select Account");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Check Balance");
                Console.WriteLine("6. Transaction History");
                Console.WriteLine("7. Transfer Money");
                Console.WriteLine("8. Exit");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        BankAccount newAccount = CreateAccount();

                        if (newAccount == null)
                            break;

                        if (accounts.ContainsKey(newAccount.AccountNumber))
                        {
                            Console.WriteLine("Account already exists.");
                        }
                        else
                        {
                            accounts.Add(newAccount.AccountNumber, newAccount);
                            currentAccount = newAccount;
                            Console.WriteLine(" Account created and selected.");
                        }
                        break;

                    case "2":
                        Console.Write("Enter Account Number: ");
                        int selectAcc = int.Parse(Console.ReadLine());

                        if (accounts.ContainsKey(selectAcc))
                        {
                            currentAccount = accounts[selectAcc];
                            Console.WriteLine("Account selected.");
                        }
                        else
                        {
                            Console.WriteLine("Account not found.");
                        }
                        break;

                    case "3":
                        if (!EnsureAccountSelected(currentAccount)) break;

                        Console.Write("Enter amount: ");
                        decimal depositAmount = decimal.Parse(Console.ReadLine());
                        currentAccount.Deposit(depositAmount);
                        break;

                    case "4":
                        if (!EnsureAccountSelected(currentAccount)) break;

                        Console.Write("Enter amount: ");
                        decimal withdrawAmount = decimal.Parse(Console.ReadLine());
                        currentAccount.Withdraw(withdrawAmount);
                        break;

                    case "5":
                        if (!EnsureAccountSelected(currentAccount)) break;
                        currentAccount.ShowBalance();
                        break;

                    case "6":
                        if (!EnsureAccountSelected(currentAccount)) break;
                        currentAccount.ShowTransactions();
                        break;

                    case "7":
                        Console.Write("From Account Number: ");
                        int fromAcc = int.Parse(Console.ReadLine());

                        Console.Write("To Account Number: ");
                        int toAcc = int.Parse(Console.ReadLine());

                        Console.Write("Enter amount: ");
                        decimal transferAmount = decimal.Parse(Console.ReadLine());

                        if (accounts.ContainsKey(fromAcc) && accounts.ContainsKey(toAcc))
                        {
                            BankService bankService = new BankService();
                            bankService.Transfer(accounts[fromAcc], accounts[toAcc], transferAmount);
                        }
                        else
                        {
                            Console.WriteLine("One or both accounts not found.");
                        }
                        break;

                    case "8":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        static BankAccount CreateAccount()
        {
            Console.WriteLine("\nSelect Account Type:");
            Console.WriteLine("1. Savings Account");
            Console.WriteLine("2. Current Account");
            Console.Write("Choice: ");
            string type = Console.ReadLine();

            Console.Write("Enter Account Number: ");
            int accNo = int.Parse(Console.ReadLine());

            Console.Write("Enter Account Holder Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Initial Balance: ");
            decimal balance = decimal.Parse(Console.ReadLine());

            if (type == "1")
                return new SavingsAccount(accNo, name, balance);
            else if (type == "2")
                return new CurrentAccount(accNo, name, balance);

            Console.WriteLine("Invalid account type.");
            return null;
        }

        static bool EnsureAccountSelected(BankAccount account)
        {
            if (account == null)
            {
                Console.WriteLine("No account selected.");
                return false;
            }
            return true;
        }
    }
}
