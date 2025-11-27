using EventManagerClass;
using PersonClass;
using System;
using System.Collections.Generic;
namespace Ne_Tumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("Задача 1");
            EventManager manager = new EventManager();
            manager.LoadSampleStudents();
            string empty = String.Empty;
            while (string.IsNullOrEmpty(empty))
            {
                Console.Clear();
                Console.WriteLine("1. Создать мероприятие");
                Console.WriteLine("2. Показать студентов");
                Console.WriteLine("3. Добавить студента");
                Console.WriteLine("4. Выйти");
                Console.Write("Выберите: ");
                string choice = Console.ReadLine();
                if (choice == "1") manager.CreateEvent();
                else if (choice == "2") manager.ShowStudents();
                else if (choice == "3") manager.AddStudent();
                else if (choice == "4") break;
            }
            //2
            Console.WriteLine("\nЗадача 2");
            // Список людей с их увлечениями
            List<Person> people = new List<Person>
            {
                new Person("Анна", "выход сериала"),
                new Person("Борис", "концерт"),
                new Person("Виктор", "выход сериала"),
                new Person("Дарья", "спорт"),
                new Person("Елена", "концерт")
            };
            // Вывод списка людей
            Console.WriteLine("Список людей:");
            for (int i = 0; i < people.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {people[i].Name} - увлечение: {people[i].Hobby}");
            }
            // Ввод события
            Console.WriteLine("\nВведите событие:");
            Console.WriteLine("- выход сериала");
            Console.WriteLine("- концерт");
            Console.WriteLine("- спорт");
            Console.Write("Ваш выбор: ");
            string eventName = Console.ReadLine();

            // Проверка реакции каждого человека
            Console.WriteLine($"\nРеакции на событие '{eventName}':");
            bool foundReaction = false;

            foreach (var person in people)
            {
                if (person.Hobby.ToLower() == eventName.ToLower())
                {
                    Console.WriteLine($"{person.Name}: 'Ура! Я ждал(а) этого!'");
                    foundReaction = true;
                }
            }
            if (!foundReaction)
            {
                Console.WriteLine("Никто этим не увлекается");
            }
            Console.ReadKey();
        }
    }
}
