using System;
using BankApplication2;
using System.Collections;
namespace BankFactory2
{
    public class BankFactory
    {
        // Хеш таблица для хранения всех объектов банковских счетов
        private Hashtable accountsTable = new Hashtable();
        // Перегруженные методы создания счета
        // метод 1 только имя владельца (начальный баланс = 0)
        public int CreateAccount(string ownerName)
        {
            BankAccount2 account = new BankAccount2(ownerName, 0);
            accountsTable.Add(account.AccountNumber, account);
            Console.WriteLine($"Создан счет {account.AccountNumber} для {ownerName}");
            return account.AccountNumber;
        }
        // метод 2 имя владельца и начальный баланс
        public int CreateAccount(string ownerName, decimal initialBalance)
        {
            BankAccount2 account = new BankAccount2(ownerName, initialBalance);
            accountsTable.Add(account.AccountNumber, account);
            Console.WriteLine($"Создан счет {account.AccountNumber} для {ownerName} с начальным балансом {initialBalance}");
            return account.AccountNumber;
        }
        // метод 3 все параметры (номер счета, имя владельца, начальный баланс)
        public int CreateAccount(int accountNumber, string ownerName, decimal initialBalance)
        {
            BankAccount2 account = new BankAccount2(accountNumber, ownerName, initialBalance);
            accountsTable.Add(account.AccountNumber, account);
            Console.WriteLine($"Создан счет {account.AccountNumber} для {ownerName} с начальным балансом {initialBalance}");
            return account.AccountNumber;
        }
        public bool CloseAccount(int accountNumber)
        {
            if (accountsTable.ContainsKey(accountNumber)) //ContainsKey определяет, содержит ли объект Hashtable указанный ключ
            {
                accountsTable.Remove(accountNumber);
                Console.WriteLine($"Счет {accountNumber} закрыт и удален из системы");
                return true;
            }
            else
            {
                Console.WriteLine($"Счет {accountNumber} не найден");
                return false;
            }
        }
        // Метод для получения счета по номеру
        public BankAccount2 GetAccount(int accountNumber)
        {
            return accountsTable[accountNumber] as BankAccount2;
        }
        public void DisplayAllAccounts()
        {
            Console.WriteLine("\nВСЕ СЧЕТА В СИСТЕМЕ");
            if (accountsTable.Count == 0)
            {
                Console.WriteLine("Счетов нет");
                return;
            }
            foreach (DictionaryEntry entry in accountsTable) //DictionaryEntry определяет пару "ключ-значение" которую можно задать или извлечь
            {
                BankAccount2 account = entry.Value as BankAccount2;
                account.DisplayInfo();
            }
            Console.WriteLine($"Всего счетов: {accountsTable.Count}");
        }
    }
}
