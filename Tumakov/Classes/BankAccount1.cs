using Tumakov.Enumes;

namespace Tumakov.Classes
{
    class BankAccount1
    {
        private static int _lastAccountNumber = 1;
        public int AccountNumber { get; private set; }
        public decimal Balance { get; private set; }
        public AccountType AccountType { get; private set; }
        public BankAccount1()
        {
            AccountNumber = GenerateAccountNumber();
            Balance = 0m;
            AccountType = AccountType.Current;
        }
        public BankAccount1(decimal balance)
        {
            AccountNumber = GenerateAccountNumber();
            Balance = balance;
            AccountType = AccountType.Current;
        }
        public BankAccount1(AccountType accountType)
        {
            AccountNumber = GenerateAccountNumber();
            Balance = 0m;
            AccountType = accountType;
        }
        public BankAccount1(decimal balance, AccountType accountType)
        {
            AccountNumber = GenerateAccountNumber();
            Balance = balance;
            AccountType = accountType;
        }

        /// <summary> Генерация уникального номера счёта </summary>
        private static int GenerateAccountNumber()
        {
            return _lastAccountNumber++;
        }

        /// <summary> Пополнение счёта </summary>
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения должна быть положительной.");
            Balance += amount;
        }

        /// <summary> Снятие со счета </summary>
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма снятия должна быть положительной.");
            if (amount > Balance)
                return false;
            Balance -= amount;
            return true;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Номер: {AccountNumber}, Тип: {AccountType}, Баланс: {Balance:C}");
        }
    }
}
