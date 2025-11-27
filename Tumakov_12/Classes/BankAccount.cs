using System;
using System.Collections;
namespace BankApplication
{
    public class BankAccount
    {
        private static int nextAccountNumber = 1;
        public int AccountNumber { get; private set; }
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
            if (accountNumber >= nextAccountNumber)
            {
                nextAccountNumber = accountNumber + 1;
            }
        }
        // Переопределение оператора ==
        public static bool operator == (BankAccount account1, BankAccount account2)
        {
            // Если обе ссылки null или ссылаются на один объект
            if (ReferenceEquals(account1, account2)) // ReferenceEquals определяет, совпадают ли указанные экземпляры
                return true;
            // Если одна из ссылок null
            if (ReferenceEquals(account1, null) || ReferenceEquals(account2, null)) // ReferenceEquals определяет, совпадают ли указанные экземпляры
                return false;
            // Сравниваем по значению всех полей
            return account1.AccountNumber == account2.AccountNumber &&account1.OwnerName == account2.OwnerName && account1.Balance == account2.Balance;
        }
        // Переопределение оператора !=
        public static bool operator !=(BankAccount account1, BankAccount account2)
        {
            return !(account1 == account2);
        }
        // Переопределение метода Equals
        public override bool Equals(object obj)
        {
            // ПЕРВАЯ ПРОВЕРКА: объект не существует
            if (obj == null)
            {
                return false;
            }
            // ВТОРАЯ ПРОВЕРКА: объект неправильного типа
            if (!(obj is BankAccount))
            {
                return false;
            }
            BankAccount otherAccount = (BankAccount)obj;  // Приводим к правильному типу
            return this == otherAccount;
        }
        // Переопределение метода GetHashCode
        public override int GetHashCode()
        {
            unchecked // Позволяет переполнение без исключения
            {
                int hash = 17;
                hash = hash * 23 + AccountNumber.GetHashCode();
                hash = hash * 23 + (OwnerName != null ? OwnerName.GetHashCode() : 0); //тернарный оператор
                hash = hash * 23 + Balance.GetHashCode();
                return hash;
            }
        }
        // Переопределение метода ToString
        public override string ToString()
        {
            return $"Счет: {AccountNumber}, Владелец: {OwnerName}, Баланс: {Balance:C}";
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
        private Hashtable accountsTable = new Hashtable();
        public int CreateAccount(string ownerName)
        {
            BankAccount account = new BankAccount(ownerName, 0);
            accountsTable.Add(account.AccountNumber, account);
            Console.WriteLine($"Создан счет {account.AccountNumber} для {ownerName}");
            return account.AccountNumber;
        }
        public int CreateAccount(string ownerName, decimal initialBalance)
        {
            BankAccount account = new BankAccount(ownerName, initialBalance);
            accountsTable.Add(account.AccountNumber, account);
            Console.WriteLine($"Создан счет {account.AccountNumber} для {ownerName} с начальным балансом {initialBalance}");
            return account.AccountNumber;
        }
        public int CreateAccount(int accountNumber, string ownerName, decimal initialBalance)
        {
            BankAccount account = new BankAccount(accountNumber, ownerName, initialBalance);
            accountsTable.Add(account.AccountNumber, account);
            Console.WriteLine($"Создан счет {account.AccountNumber} для {ownerName} с начальным балансом {initialBalance}");
            return account.AccountNumber;
        }
        public bool CloseAccount(int accountNumber)
        {
            if (accountsTable.ContainsKey(accountNumber))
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
            foreach (DictionaryEntry entry in accountsTable)
            {
                BankAccount account = entry.Value as BankAccount;
                account.DisplayInfo();
            }
            Console.WriteLine($"Всего счетов: {accountsTable.Count}");
        }
    }
}
