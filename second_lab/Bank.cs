namespace second_lab
{

    public abstract class Account
    {
        private decimal _balance;

        public decimal Balance
        {
            get => _balance;
            protected set => _balance = value;
        }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public abstract void Withdraw(decimal amount);

        public virtual decimal CalculateInterest()
        {
            return Balance * 0.01m;
        }
    }

    public class SavingsAccount : Account
    {
        private decimal _minimumBalance;

        public decimal MinimumBalance
        {
            get => _minimumBalance;
            private set => _minimumBalance = value;
        }

        public SavingsAccount()
        {
            MinimumBalance = 100m;
        }

        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < MinimumBalance)
                throw new InvalidOperationException("Cannot go below minimum balance");

            Balance -= amount;
        }
    }

    public class CheckingAccount : Account
    {
        private decimal _overdraftLimit;

        public decimal OverdraftLimit
        {
            get => _overdraftLimit;
            private set => _overdraftLimit = value;
        }

        public CheckingAccount()
        {
            OverdraftLimit = 500m;
        }

        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < -OverdraftLimit)
                throw new InvalidOperationException("Overdraft limit exceeded");

            Balance -= amount;
        }
    }

    public class FixedDepositAccount : Account
    {
        private DateTime _maturityDate;

        public DateTime MaturityDate
        {
            get => _maturityDate;
            private set => _maturityDate = value;
        }

        public FixedDepositAccount(DateTime maturityDate)
        {
            MaturityDate = maturityDate;
        }

        public override void Withdraw(decimal amount)
        {
            if (DateTime.Now < MaturityDate)
                throw new InvalidOperationException("Cannot withdraw before maturity date");

            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds");

            Balance -= amount;
        }

        public override decimal CalculateInterest()
        {
            return Balance * 0.05m;
        }
    }

    public class Bank
    {
        public void ProcessWithdrawal(Account account, decimal amount)
        {
            try
            {
                account.Withdraw(amount);
                Console.WriteLine($"Successfully withdrew {amount}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Withdrawal failed: {ex.Message}");
            }
        }

        public void Transfer(Account from, Account to, decimal amount)
        {
            from.Withdraw(amount);
            to.Deposit(amount);
        }
    }
}
