using System;
using BankApplication;
using Rational_Class;
using ComplexNumber_Class;
namespace Tumakov_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("Упр.1");
            // Создаем фабрику счетов
            BankAccountFactory factory = new BankAccountFactory();
            // Создаем несколько счетов
            Console.WriteLine("\nСОЗДАНИЕ СЧЕТОВ:");
            int account1 = factory.CreateAccount("Иван");
            int account2 = factory.CreateAccount("Ильгамыч", 1000m);
            int account3 = factory.CreateAccount(999, "Кирилл", 5000m);
            // Получаем объекты счетов
            BankAccount acc1 = factory.GetAccount(account1);
            BankAccount acc2 = factory.GetAccount(account2);
            BankAccount acc3 = factory.GetAccount(account3);
            // Тестирование ToString()
            Console.WriteLine("\nМетод ToString():");
            Console.WriteLine("acc1: " + acc1.ToString());
            Console.WriteLine("acc2: " + acc2.ToString());
            Console.WriteLine("acc3: " + acc3.ToString());
            // Тестирование операторов == и !=
            Console.WriteLine("\nОператоры == и !=:");
            Console.WriteLine($"acc1 == acc2: {acc1 == acc2}");
            Console.WriteLine($"acc1 != acc2: {acc1 != acc2}");
            // Создаем копию счета для тестирования сравнения
            BankAccount acc1Copy = new BankAccount(acc1.AccountNumber, acc1.OwnerName, acc1.Balance);
            Console.WriteLine($"acc1 == acc1Copy: {acc1 == acc1Copy}");
            Console.WriteLine($"acc1 != acc1Copy: {acc1 != acc1Copy}");
            // Тестирование с null
            Console.WriteLine($"acc1 == null: {acc1 == null}");
            Console.WriteLine($"null == acc2: {null == acc2}");
            // Тестирование метода Equals
            Console.WriteLine("\nМетод Equals():");
            Console.WriteLine($"acc1.Equals(acc2): {acc1.Equals(acc2)}");
            Console.WriteLine($"acc1.Equals(acc1Copy): {acc1.Equals(acc1Copy)}");
            Console.WriteLine($"acc1.Equals(null): {acc1.Equals(null)}");
            // Тестирование GetHashCode
            Console.WriteLine("\nМетод GetHashCode():");
            Console.WriteLine($"acc1.GetHashCode(): {acc1.GetHashCode()}");
            Console.WriteLine($"acc2.GetHashCode(): {acc2.GetHashCode()}");
            //2
            Console.WriteLine("\nУпр.2");
            Rational a = new Rational(1, 2);
            Rational b = new Rational(3, 4);
            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"a == b: {a == b}");
            Console.WriteLine($"a != b: {a != b}");
            Console.WriteLine($"a < b: {a < b}");
            Console.WriteLine($"a > b: {a > b}");
            Console.WriteLine($"a <= b: {a <= b}");
            Console.WriteLine($"a >= b: {a >= b}");
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a / b = {a / b}");
            Console.WriteLine($"a % b = {a % b}");
            a++; // 3/2
            Console.WriteLine($"a++ = {a}");
            a--; // 1/2
            Console.WriteLine($"a-- = {a}");
            float f = (float)a;
            Console.WriteLine($"(float)a = {f}"); // 1/2=0.5f
            int i = (int)new Rational(5, 2); // 5/2=2.5 - int - 2
            Console.WriteLine($"(int)5/2 = {i}");
            //Дз1
            Console.WriteLine("\nДз 1");
            // Создаем два комплексных числа
            ComplexNumber num1 = new ComplexNumber(3, 4);  // 3 + 4i
            ComplexNumber num2 = new ComplexNumber(1, -2); // 1 - 2i
            Console.WriteLine($"Число 1: {num1}"); 
            Console.WriteLine($"Число 2: {num2}");
            Console.WriteLine();
            // Демонстрация операций
            ComplexNumber sum = num1.Add(num2); //(3 + 4i) + (1 - 2i) = (3 + 1) + (4 - 2)i = 4 + 2i
            Console.WriteLine($"Сложение: {num1} + {num2} = {sum}"); 
            ComplexNumber difference = num1.Subtract(num2); //(3 + 4i) -(1 - 2i) = (3 - 1) + (4 - (-2))i = 2 + 6i
            Console.WriteLine($"Вычитание: {num1} - {num2} = {difference}");
            ComplexNumber product = num1.Multiply(num2); // (3 + 4i) × (1 - 2i) = (3×1 - 4×(-2)) +(3×(-2) + 4×1)i =(3 + 8) + (-6 + 4)i =11 - 2i
            Console.WriteLine($"Умножение: {num1} * {num2} = {product}");
            // Проверка на равенство
            Console.WriteLine($"\nПроверка на равенство:");
            Console.WriteLine($"{num1} == {num2} : {num1.Equals(num2)}"); //3 + 4i == 1 - 2i : False
            ComplexNumber num3 = new ComplexNumber(3, 4);
            Console.WriteLine($"{num1} == {num3} : {num1.Equals(num3)}"); //3 + 4i == 3 + 4i : True
            Console.WriteLine("Дз 2");
            Console.WriteLine("Не сделал");
        }
    }
}
