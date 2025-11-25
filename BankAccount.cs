namespace lab7dz
{
    internal class BankAccount
    {
        public string AccountNumber;
        private decimal Balance;

        public BankAccount(string accountNumber, decimal initialBalance = 0)
        {
            this.AccountNumber = accountNumber;
            this.Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            this.Balance = this.Balance + amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= this.Balance)
            {
                this.Balance = this.Balance - amount;
            }
            else
            {
                Console.WriteLine("Недостаточно средств на счете");
            }
        }

        public void PrintBalance()
        {
            Console.WriteLine($"Текущий баланс: {this.Balance}$");
        }
    }
}
