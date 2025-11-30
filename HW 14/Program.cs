using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Исходный список студентов
        var students = new List<Student>
        {
            new Student { Name = "Анна", GroupName = "Группа 1", Age = 19, AverageGrade = 95.2 },
            new Student { Name = "Борис", GroupName = "Группа 1", Age = 20, AverageGrade = 99.8 },
            new Student { Name = "Виктор", GroupName = "Группа 1", Age = 18, AverageGrade = 87.5 },
            new Student { Name = "Галина", GroupName = "Группа 1", Age = 21, AverageGrade = 92.1 },

            new Student { Name = "Дмитрий", GroupName = "Группа 2", Age = 22, AverageGrade = 88.3 },
            new Student { Name = "Елена", GroupName = "Группа 2", Age = 20, AverageGrade = 92.1 },
            new Student { Name = "Иван", GroupName = "Группа 2", Age = 22, AverageGrade = 75.4 },

            new Student { Name = "Ксения", GroupName = "Группа 3", Age = 22, AverageGrade = 72.5 }
        };

        // Группировка и расчёт статистики
        var groupStats = students
            .GroupBy(s => s.GroupName)
            .Select(g => new
            {
                GroupName = g.Key,
                Count = g.Count(),
                AverageAge = g.Average(s => s.Age),
                MaxGrade = g.Max(s => s.AverageGrade)
            })
            .OrderBy(s => s.GroupName);

        // Вывод отчёта
        Console.WriteLine("--- Статистика по студенческим группам ---");
        foreach (var stat in groupStats)
        {
            Console.WriteLine($"Группа: {stat.GroupName}");
            Console.WriteLine($"  - Количество студентов: {stat.Count}");
            Console.WriteLine($"  - Средний возраст: {stat.AverageAge:F1}");
            Console.WriteLine($"  - Максимальный балл: {stat.MaxGrade:F1}");
        }
    }
}