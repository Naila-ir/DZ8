using Tumakov.Classes;
using Tumakov.Enumes;

namespace Tumakov
{
    class Program
    {
        static void Main()
        {
            //Упр. 9.1
            Console.WriteLine("Упражнение 9.1");
            Console.WriteLine("Созданы счета:");
            BankAccount1 acc1 = new BankAccount1();
            acc1.PrintInfo();
            BankAccount1 acc2 = new BankAccount1(1500.50m);
            acc2.PrintInfo();
            BankAccount1 acc3 = new BankAccount1(AccountType.Savings);
            acc3.PrintInfo();
            BankAccount1 acc4 = new BankAccount1(2500m, AccountType.Current);
            acc4.PrintInfo();
            acc2.Deposit(499.50m);
            acc4.Withdraw(300m);
            Console.WriteLine("\nПосле операций:");
            acc2.PrintInfo();
            acc4.PrintInfo();

            //Упр. 9.2
            Console.WriteLine("\nУпражнение 9.2");
            BankAccount2 account = new BankAccount2(1000m, AccountType.Savings);
            account.PrintInfo();
            account.Deposit(500m);
            account.Withdraw(200m);
            account.Withdraw(100m);
            account.Deposit(350m);
            Console.WriteLine("\nТекущий баланс:");
            account.PrintInfo();
            account.ShowTransactions();

            //ДЗ 9.1
            Console.WriteLine("\nДомашнее задание 9.2");
            List<Song> songs = new List<Song>();
            Song song1 = new Song("Растает лед", "Андрей Бирин");
            songs.Add(song1);
            Song song2 = new Song("Это цель", "Анна Бутурлина", song1);
            songs.Add(song2);
            Song song3 = new Song("Крылья", "лампабикт", song2);
            songs.Add(song3);
            Song song4 = new Song("Wonderful! Wonderful!", "Johnny Mathis", song3);
            songs.Add(song4);
            Song mySong = new Song();
            songs.Add(mySong);
            Console.WriteLine("\nСписок песен:");
            foreach (Song song in songs)
            {
                Console.WriteLine(song.PrintInfo());
            }
            Console.WriteLine("\nСравнение первой и второй песни:");
            if (song1.Equals(song2))
                Console.WriteLine("Песни одинаковы.");
            else
                Console.WriteLine("Песни различаются.");
        }
    }
}