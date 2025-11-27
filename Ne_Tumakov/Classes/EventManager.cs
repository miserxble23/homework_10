using Students;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace EventManagerClass
{
    public class EventManager
    {
        private List<Student> students = new List<Student>();
        private string eventsFile = "events.txt";
        public void LoadSampleStudents()
        {
            students.Add(new Student { Name = "Иван", Group = "Группа А" });
            students.Add(new Student { Name = "Петр", Group = "Группа А" });
            students.Add(new Student { Name = "Мария", Group = "Группа Б" });
            students.Add(new Student { Name = "Анна", Group = "Группа Б" });
            students.Add(new Student { Name = "Сергей", Group = "Группа А" });
            students.Add(new Student { Name = "Ильхам", Group = "Группа Б" });
        }
        public void CreateEvent()
        {
            Console.Write("Название мероприятия: ");
            string eventName = Console.ReadLine();
            Console.Write("Дата: ");
            string date = Console.ReadLine();
            Console.Write("Сколько человек от каждой группы: ");
            int perGroup = int.Parse(Console.ReadLine());
            // Получаем уникальные группы
            HashSet<string> groupSet = new HashSet<string>();
            foreach (Student student in students)
            {
                groupSet.Add(student.Group);
            }
            List<string> groups = new List<string>(groupSet);
            // Проверяем что есть минимум 2 группы
            if (groups.Count < 2)
            {
                Console.WriteLine("Нужно минимум 2 группы!");
                Console.ReadKey();
                return;
            }
            // Выбираем участников
            List<Student> participants = new List<Student>();
            foreach (string group in groups)
            {
                // Находим всех студентов этой группы
                List<Student> groupStudents = new List<Student>();
                foreach (Student student in students)
                {
                    if (student.Group == group)
                    {
                        groupStudents.Add(student);
                    }
                }
                // Сортируем студентов по количеству участий (от меньшего к большему)
                for (int i = 0; i < groupStudents.Count - 1; i++)
                {
                    for (int j = i + 1; j < groupStudents.Count; j++)
                    {
                        if (groupStudents[i].EventsParticipated > groupStudents[j].EventsParticipated)
                        {
                            Student temp = groupStudents[i];
                            groupStudents[i] = groupStudents[j];
                            groupStudents[j] = temp;
                        }
                    }
                }

                // Берем нужное количество студентов
                List<Student> selectedStudents = new List<Student>();
                int countToTake = Math.Min(perGroup, groupStudents.Count);

                for (int i = 0; i < countToTake; i++)
                {
                    selectedStudents.Add(groupStudents[i]);
                }
                // Добавляем в общий список
                foreach (Student student in selectedStudents)
                {
                    participants.Add(student);
                }
                // Увеличиваем счетчик участий
                foreach (Student student in selectedStudents)
                {
                    student.EventsParticipated++;
                }
                Console.WriteLine($"Группа {group}: выбрано {selectedStudents.Count} студентов");
            }
            // Записываем в файл
            using (StreamWriter writer = new StreamWriter(eventsFile, true))
            {
                writer.WriteLine($"{date}; {eventName}");
                foreach (var student in participants)
                {
                    writer.WriteLine($"  - {student.Name} ({student.Group})");
                }
                writer.WriteLine();
            }
            Console.WriteLine($"Мероприятие создано - {eventName}! Дата - {date}! Участников: {participants.Count}");
            Console.ReadKey();
        }
        public void ShowStudents()
        {
            Console.WriteLine("\nСписок студентов:");
            foreach (var student in students)
            {
                Console.WriteLine($"{student.Name}  {student.Group}  Участий: {student.EventsParticipated}");
            }
            Console.ReadKey();
        }
        public void AddStudent()
        {
            Console.WriteLine("\nДобавление студента:");
            Console.Write("Имя студента: ");
            string name = Console.ReadLine();
            Console.Write("Группа: ");
            string group = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(group))
            {
                students.Add(new Student { Name = name, Group = group });
                Console.WriteLine("Студент добавлен!");
            }
            else
            {
                Console.WriteLine("Ошибка: имя и группа не могут быть пустыми!");
            }
            Console.ReadKey();
        }
    }
}
