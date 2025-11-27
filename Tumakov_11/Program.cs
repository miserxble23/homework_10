using System;
using BankApplication;
using BankFactory2;
using BankApplication2;
namespace Tumakov_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("Упр.1");
            // Создаем фабрику счетов
            BankAccountFactory factory = new BankAccountFactory();
            // Создаем несколько счетов разными способами
            Console.WriteLine("\nСОЗДАНИЕ СЧЕТОВ:");
            int account1 = factory.CreateAccount("Иван");
            int account2 = factory.CreateAccount("Ильгамыч", 1000m);
            int account3 = factory.CreateAccount(999, "Кирилл", 5000m);
            Console.WriteLine("\nОПЕРАЦИИ СО СЧЕТАМИ:");
            BankAccount acc1 = factory.GetAccount(account1);
            BankAccount acc2 = factory.GetAccount(account2);
            if (acc1 != null)
            {
                acc1.Deposit(1500m);
                acc1.Withdraw(300m);
            }

            if (acc2 != null)
            {
                acc2.Withdraw(200m);
                acc2.Deposit(500m);
            }
            factory.DisplayAllAccounts();
            Console.WriteLine("\nЗАКРЫТИЕ СЧЕТА:");
            factory.CloseAccount(account2);
            factory.DisplayAllAccounts();
            //2
            Console.WriteLine("\nУпр.2");
            // Создаем фабрику счетов
            BankAccountFactory factory2 = new BankAccountFactory();
            // Создаем несколько счетов разными способами
            Console.WriteLine("\nСОЗДАНИЕ СЧЕТОВ:");
            int account_1 = factory2.CreateAccount("Сергей");
            int account_2 = factory2.CreateAccount("Володя", 2000m);
            int account_3= factory2.CreateAccount(666, "Арсений", 3000m);
            Console.WriteLine("\nОПЕРАЦИИ СО СЧЕТАМИ:");
            BankAccount acc_1 = factory2.GetAccount(account_1);
            BankAccount acc_2 = factory2.GetAccount(account_2);
            if (acc_1 != null)
            {
                acc_1.Deposit(1200m);
                acc_2.Withdraw(500m);
            }

            if (acc_2 != null)
            {
                acc_2.Withdraw(300m);
                acc_2.Deposit(200m);
            }
            factory2.DisplayAllAccounts();
            Console.WriteLine("\nЗАКРЫТИЕ СЧЕТА:");
            factory2.CloseAccount(account_2);
            factory2.DisplayAllAccounts();
            //3
            Console.WriteLine("\nДЗ.1");
            Console.WriteLine("Не сделал");
            //Dz1
            Console.WriteLine("\nДЗ.2");
            Console.WriteLine("Не сделал");
        }
    }
}
