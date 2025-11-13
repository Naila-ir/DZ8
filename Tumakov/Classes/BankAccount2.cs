using System.Collections;
using Tumakov.Enumes;

namespace Tumakov.Classes
{
    public class BankAccount2
    {

        private static int _lastAccountNumber = 1;
        public int AccountNumber { get; private set; }
        public decimal Balance { get; private set; }
        public AccountType AccountType { get; private set; }

        // Очередь для хранения всех транзакций по этому счёту
        private Queue transactions = new Queue();
        public BankAccount2()
        {
            AccountNumber = GenerateAccountNumber();
            Balance = 0m;
            AccountType = AccountType.Current;
        }
        public BankAccount2(decimal balance)
        {
            AccountNumber = GenerateAccountNumber();
            Balance = balance;
            AccountType = AccountType.Current;
        }
        public BankAccount2(AccountType accountType)
        {
            AccountNumber = GenerateAccountNumber();
            Balance = 0m;
            AccountType = accountType;
        }
        public BankAccount2(decimal balance, AccountType accountType)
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

        /// <summary> Пополнение счета </summary>
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения должна быть положительной.");
            Balance += amount;

            // создаём и сохраняем транзакцию
            BankTransaction transaction = new BankTransaction(amount);
            transactions.Enqueue(transaction);
        }

        /// <summary> Снятие средств </summary>
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма снятия должна быть положительной.");
            if (amount > Balance)
                return false;
            Balance -= amount;

            // создаём транзакцию со знаком минус
            BankTransaction transaction = new BankTransaction(-amount);
            transactions.Enqueue(transaction);
            return true;
        }

        /// <summary> Показывает все транзакции для данного счета </summary>
        public void ShowTransactions()
        {
            Console.WriteLine($"\nИстория операций по счету {AccountNumber}:");
            foreach (BankTransaction t in transactions)
            {
                t.DisplayInfo();
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Номер: {AccountNumber}, Тип: {AccountType}, Баланс: {Balance:C}");
        }
    }

}
