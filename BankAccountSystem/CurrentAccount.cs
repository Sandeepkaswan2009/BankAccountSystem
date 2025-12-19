namespace BankAccountSystem
{
    internal class CurrentAccount : BankAccount
    {
        private const decimal OverdraftLimit = 5000;

        public CurrentAccount(int accNo, string name, decimal initial)
            : base(accNo, name, initial)
        {
        }

        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < -OverdraftLimit)
            {
                Console.WriteLine("❌ Overdraft limit exceeded.");
                return;
            }

            Balance -= amount;
            Transactions.Add($"- ₹{amount} withdrawn (Current)");
            Console.WriteLine($"₹{amount} withdrawn from Current Account.");
        }
    }
}
