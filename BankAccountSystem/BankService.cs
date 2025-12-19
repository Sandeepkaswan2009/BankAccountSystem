using System;

namespace BankAccountSystem
{
    internal class BankService
    {
        public void Transfer(BankAccount from, BankAccount to, decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            decimal initialBalance = from.GetBalance();

            from.Withdraw(amount);

            // If withdrawal failed, balance won't change
            if (from.GetBalance() == initialBalance)
            {
                Console.WriteLine("Transfer failed.");
                return;
            }

            to.Deposit(amount);

            from.SaveTransaction($"→ ₹{amount} transferred to Acc {to.AccountNumber}");
            to.SaveTransaction($"← ₹{amount} received from Acc {from.AccountNumber}");

            Console.WriteLine("✅ Transfer successful.");
        }
    }
}
