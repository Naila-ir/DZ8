namespace Tumakov.Classes
{
    internal class BankTransaction
    {
        public readonly decimal Amount;
        public readonly DateTime Date;
        public BankTransaction(decimal amount)
        {
            Amount = amount;
            Date = DateTime.Now;
        }
        public void DisplayInfo()
        {
            string action = Amount >= 0 ? "Пополнение" : "Снятие";
            Console.WriteLine($"{Date:dd.MM.yyyy HH:mm:ss} — {action} {Math.Abs(Amount):C}");
        }
    }
}
