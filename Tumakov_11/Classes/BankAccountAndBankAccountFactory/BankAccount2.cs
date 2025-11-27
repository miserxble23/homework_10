using System;
using System.Collections;
namespace BankApplication2
{
    public class BankAccount2
    {
        private static int nextAccountNumber = 1;
        public int AccountNumber { get; private set; } // Только чтение извне
        public string OwnerName { get; set; }
        public decimal Balance { get; private set; }
        internal BankAccount2(string ownerName, decimal initialBalance)
        {
            AccountNumber = nextAccountNumber++;
            OwnerName = ownerName;
            Balance = initialBalance;
        }
        internal BankAccount2(int accountNumber, string ownerName, decimal initialBalance)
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
}
