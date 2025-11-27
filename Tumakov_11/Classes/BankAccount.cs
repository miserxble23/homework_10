using System;
using System.Collections;
namespace BankApplication
{
    public class BankAccount
    {
        private static int nextAccountNumber = 1;
        public int AccountNumber { get; private set; } // Только чтение извне
        public string OwnerName { get; set; }
        public decimal Balance { get; private set; }
        internal BankAccount(string ownerName, decimal initialBalance)
        {
            AccountNumber = nextAccountNumber++;
            OwnerName = ownerName;
            Balance = initialBalance;
        }
        internal BankAccount(int accountNumber, string ownerName, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = initialBalance;
            // обновляем следующий номер счета, если переданный номер больше
            if (accountNumber >= nextAccountNumber)
            {
                nextAccountNumber = accountNumber + 1;
            }
        }
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"На счет {AccountNumber} внесено: {amount}. Новый баланс: {Balance}");
            }
        }
        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Со счета {AccountNumber} снято: {amount}. Новый баланс: {Balance}");
                return true;
            }
            else
            {
                Console.WriteLine($"Недостаточно средств на счете {AccountNumber} для снятия {amount}");
                return false;
            }
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"счет: {AccountNumber}, владелец: {OwnerName}, баланс: {Balance}");
        }
    }
    public class BankAccountFactory
    {
        // Хеш таблица для хранения всех объектов банковских счетов
        private Hashtable accountsTable = new Hashtable();
        // Перегруженные методы создания счета
        // метод 1 только имя владельца (начальный баланс = 0)
        public int CreateAccount(string ownerName)
        {
            BankAccount account = new BankAccount(ownerName, 0);
            accountsTable.Add(account.AccountNumber, account);
            Console.WriteLine($"Создан счет {account.AccountNumber} для {ownerName}");
            return account.AccountNumber;
        }
        // метод 2 имя владельца и начальный баланс
        public int CreateAccount(string ownerName, decimal initialBalance)
        {
            BankAccount account = new BankAccount(ownerName, initialBalance);
            accountsTable.Add(account.AccountNumber, account);
            Console.WriteLine($"Создан счет {account.AccountNumber} для {ownerName} с начальным балансом {initialBalance}");
            return account.AccountNumber;
        }
        // метод 3 все параметры (номер счета, имя владельца, начальный баланс)
        public int CreateAccount(int accountNumber, string ownerName, decimal initialBalance)
        {
            BankAccount account = new BankAccount(accountNumber, ownerName, initialBalance);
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
        public BankAccount GetAccount(int accountNumber)
        {
            return accountsTable[accountNumber] as BankAccount;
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
                BankAccount account = entry.Value as BankAccount;
                account.DisplayInfo();
            }
            Console.WriteLine($"Всего счетов: {accountsTable.Count}");
        }
    }
}
