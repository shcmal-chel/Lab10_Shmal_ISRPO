using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab_10_homework;

class Program
{

    static async Task<int> GetDataAsync()
    {
        await Task.Delay(2000);
        return new Random().Next(1, 100);
    }
    static async Task<List<Student>> LoadStudentsAsync()
    {
        await Task.Delay(2000);
        return new List<Student>
        {
            new Student("Александр", 21),
            new Student("Ольга", 19),
            new Student("Олег", 20),
            new Student("Дмитрий", 28)
        };
    }

    static async Task Main(string[] args)
    {
        //Задание 1
        //var students = new[]
        //{
        //new {Name = "Иван", Age = 18, Group = "ИСП-232"},
        //new {Name = "Олег", Age = 18, Group = "ИСП-233"},
        //new {Name = "Санек", Age = 19, Group = "ИСП-231"},
        //new {Name = "Тимоха", Age = 20, Group = "ИСП-234"},
        //new {Name = "Люся", Age = 17, Group = "ИСП-235"}
        // };
        //Console.WriteLine("Список студентов:");
        //foreach (var student in students)
        //{
        //    Console.WriteLine($"{student.Name} ({student.Age}) - {student.Group}");
        //}

        //Задание 2

        //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
        //List<int> evenNumbers = new List<int>();
        //foreach (var num in numbers)
        //{
        //    if (num % 2 == 0)
        //        evenNumbers.Add(num);
        //}

        //List<int> numNumbers = new List<int>();
        //foreach (var num1 in numbers)
        //{
        //    if (num1 % 3 == 0)
        //        numNumbers.Add(num1);
        //}
        //Console.WriteLine("Четные числа:");
        //foreach (var num in evenNumbers)
        //{
        //    Console.WriteLine(num + " ");
        //}
        //Console.WriteLine();
        //Console.WriteLine("Кратные трем:");
        //foreach (var num in numNumbers)
        //{
        //    Console.WriteLine(num + " ");
        //}

        //Задание 3

        //List<IPrintable> items = new List<IPrintable>
        //{
        //    new Book("Война и мир","Лев Толстой",1869),
        //    new Magazine("Читай Город","АСТ")
        //};

        //foreach (IPrintable item in items)
        //{
        //    item.PrintInfo();
        //}

        //Задание 4

        //string[] cities = {
        //    "Москва",
        //    "Санкт-Петербург",
        //    "Новосибирск",
        //    "Екатеринбург",
        //    "Казань",
        //    "Краснодар"
        //};


        //var citiesStartingWithK = cities
        //    .Where(city => city.StartsWith("К"))
        //    .OrderBy(city => city.Length);

        //Console.WriteLine("Города, начинающиеся на 'К' (отсортированные по длине):");
        //foreach (var city in citiesStartingWithK)
        //{
        //    Console.WriteLine($"{city}");
        //}
        //Console.WriteLine();


        //var citiesLongerThan6 = cities
        //    .Where(city => city.Length > 6);

        //Console.WriteLine("Города длиной более 6 символов:");
        //foreach (var city in citiesLongerThan6)
        //{
        //    Console.WriteLine($"{city}");
        //}
        //Console.WriteLine();

        //var combinedQuery = cities
        //    .Where(city => city.StartsWith("К") && city.Length > 6)
        //    .OrderBy(city => city);

        //Console.WriteLine("Города на 'К' длиной более 6 символов (отсортированные по алфавиту):");
        //foreach (var city in combinedQuery)
        //{
        //    Console.WriteLine(city);
        //}

        //Задание 5


        //Console.WriteLine("Ждём данные…");

        //Task<int> dataTask = GetDataAsync();

        //int result = await dataTask;

        //Console.WriteLine("Данные получены!");
        //Console.WriteLine($"Результат: {result}");


        //Задание 6

        Console.WriteLine("Загрузка данных...");
        var students = await LoadStudentsAsync();

        Console.WriteLine();

        List<IPerson> people = new List<IPerson>();
        people.AddRange(students);
        people.Add(new Teacher("Иван Петров", "Информатика"));
        people.Add(new Teacher("Мария Сидорова", "Математика"));
        people.Add(new Teacher("Денис Леонтьев", "Информатика"));
        people.Add(new Teacher("Лариса Прожейко", "Информатика"));

        Console.WriteLine("Студенты старше 20 лет:");
        var twentyStedents = people
            .OfType<Student>()
            .Where(s => s.Age > 20);

        foreach (var student in twentyStedents) 
        {
            Console.WriteLine(student.GetInfo());
        }

        Console.WriteLine();

        Console.WriteLine("Учителя одной кафедры:");
        var teachers = people
            .OfType<Teacher>()
            .Where(t => t.Subject == "Информатика");

        foreach(var teacher in teachers)
        {
            Console.WriteLine(teacher.GetInfo());
        }

        Console.WriteLine();

        Console.WriteLine("Сортировка по имени:");
        var sorted = people.OrderBy(p => p.GetInfo());

        foreach (var person in sorted)
        {
            Console.WriteLine(person.GetInfo());
            Console.WriteLine();
        }

        Console.WriteLine("Завершение загрузки...");
        var studentss = await LoadStudentsAsync();

    }
}