namespace BankAccountSystem
{
    internal class SavingsAccount : BankAccount
    {
        private const decimal MinimumBalance = 1000;

        public SavingsAccount(int accNo, string name, decimal initial)
            : base(accNo, name, initial)
        {
        }

        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < MinimumBalance)
            {
                Console.WriteLine("❌ Minimum balance of ₹1000 must be maintained.");
                return;
            }

            Balance -= amount;
            Transactions.Add($"- ₹{amount} withdrawn (Savings)");
            Console.WriteLine($"₹{amount} withdrawn from Savings Account.");
        }
    }
}
