using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

interface IPrintable
{
    void PrintInfo();
}

interface IPerson
{
    string Name { get; set; }
    int Age { get; set; }
    string GetDescription();
}

class Book : IPrintable
{
    public string Title { get; set; }
    public string Author { get; set; }

    public void PrintInfo()
    {
        Console.WriteLine($"Книга: \"{Title}\", Автор: {Author}");
    }
}

class Magazine : IPrintable
{
    public string Title { get; set; }
    public string Publisher { get; set; }

    public void PrintInfo()
    {
        Console.WriteLine($"Журнал: \"{Title}\", Издатель: {Publisher}");
    }
}

class Student : IPerson
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Group { get; set; }

    public string GetDescription()
    {
        return $"Студент {Name}, {Age} лет, группа {Group}";
    }
}

class Teacher : IPerson
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Department { get; set; }

    public string GetDescription()
    {
        return $"Преподаватель {Name}, {Age} лет, кафедра {Department}";
    }
}

class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== ЗАДАНИЕ 1: Анонимные типы ===");

        Console.Write("Введите имя студента: ");
        string name = Console.ReadLine();

        Console.Write("Введите возраст студента: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Введите группу студента: ");
        string group = Console.ReadLine();

        var student1 = new { Name = name, Age = age, Group = group };
        Console.WriteLine($"\nСоздан студент: {student1.Name}, Возраст: {student1.Age}, Группа: {student1.Group}");

        Console.WriteLine("\nСоздайте 5 студентов:");
        var students = new List<object>();

        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"\nСтудент {i}:");
            Console.Write("Имя: ");
            string studentName = Console.ReadLine();

            Console.Write("Возраст: ");
            int studentAge = int.Parse(Console.ReadLine());

            Console.Write("Группа: ");
            string studentGroup = Console.ReadLine();

            students.Add(new { Name = studentName, Age = studentAge, Group = studentGroup });
        }

        Console.WriteLine("\n┌───────────────────────┬─────┬──────────┐");
        Console.WriteLine("│ Имя                   │ Возр│ Группа   │");
        Console.WriteLine("├───────────────────────┼─────┼──────────┤");

        foreach (var student in students)
        {
            var s = (dynamic)student;
            Console.WriteLine($"│ {s.Name,-22}│ {s.Age,-4}│ {s.Group,-9}│");
        }
        Console.WriteLine("└───────────────────────┴─────┴──────────┘");
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 2: Лямбда-выражения ===");

        Console.Write("Введите количество чисел (от 1 до N): ");
        int n = int.Parse(Console.ReadLine());
        List<int> numbers = Enumerable.Range(1, n).ToList();

        Console.WriteLine($"\nВсе числа от 1 до {n}: {string.Join(", ", numbers)}");

        List<int> evenNumbers = numbers.FindAll(num => num % 2 == 0);
        Console.WriteLine($"Чётные числа: {string.Join(", ", evenNumbers)}");

        List<int> multiplesOfThree = numbers.FindAll(num => num % 3 == 0);
        Console.WriteLine($"Кратные 3: {string.Join(", ", multiplesOfThree)}");
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 3: Интерфейсы ===");

        var printables = new List<IPrintable>();

        Console.Write("Сколько книг добавить? ");
        int bookCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < bookCount; i++)
        {
            Console.WriteLine($"\nКнига {i + 1}:");
            Console.Write("Название: ");
            string bookTitle = Console.ReadLine();

            Console.Write("Автор: ");
            string bookAuthor = Console.ReadLine();

            printables.Add(new Book { Title = bookTitle, Author = bookAuthor });
        }

        Console.Write("\nСколько журналов добавить? ");
        int magazineCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < magazineCount; i++)
        {
            Console.WriteLine($"\nЖурнал {i + 1}:");
            Console.Write("Название: ");
            string magazineTitle = Console.ReadLine();

            Console.Write("Издатель: ");
            string magazinePublisher = Console.ReadLine();

            printables.Add(new Magazine { Title = magazineTitle, Publisher = magazinePublisher });
        }

        Console.WriteLine("\nСписок изданий:");
        foreach (var item in printables)
        {
            item.PrintInfo();
        }
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 4: LINQ-запросы ===");

        Console.Write("Введите количество городов: ");
        int cityCount = int.Parse(Console.ReadLine());

        var cities = new List<string>();
        for (int i = 0; i < cityCount; i++)
        {
            Console.Write($"Город {i + 1}: ");
            cities.Add(Console.ReadLine());
        }

        Console.WriteLine($"\nВсе города: {string.Join(", ", cities)}");

        Console.Write("\nВведите букву для поиска городов: ");
        char letter = Console.ReadLine()[0];
        var citiesStartingWithLetter = cities.Where(c => c.StartsWith(letter.ToString(), StringComparison.OrdinalIgnoreCase));
        Console.WriteLine($"Города на '{letter}': {string.Join(", ", citiesStartingWithLetter)}");

        var sortedByLength = cities.OrderBy(c => c.Length);
        Console.WriteLine($"Сортировка по длине: {string.Join(", ", sortedByLength)}");

        Console.Write("\nВведите минимальную длину города: ");
        int minLength = int.Parse(Console.ReadLine());
        var longCities = cities.Where(c => c.Length > minLength);
        Console.WriteLine($"Города длиной > {minLength} символов: {string.Join(", ", longCities)}");
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 5: Асинхронное программирование ===");

        Console.Write("Введите время задержки (в секундах): ");
        int delaySeconds = int.Parse(Console.ReadLine());

        Console.WriteLine("Ждём данные…");
        int result = await GetDataAsync(delaySeconds);
        Console.WriteLine($"Данные получены: {result}");
        Console.WriteLine();

        Console.WriteLine("=== ЗАДАНИЕ 6: Мини-проект 'Университет' ===");

        var university = new List<IPerson>();

        Console.Write("Сколько студентов добавить? ");
        int studentCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < studentCount; i++)
        {
            Console.WriteLine($"\nСтудент {i + 1}:");
            Console.Write("Имя: ");
            string studentName = Console.ReadLine();

            Console.Write("Возраст: ");
            int studentAge = int.Parse(Console.ReadLine());

            Console.Write("Группа: ");
            string studentGroup = Console.ReadLine();

            university.Add(new Student { Name = studentName, Age = studentAge, Group = studentGroup });
        }

        Console.Write("\nСколько преподавателей добавить? ");
        int teacherCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < teacherCount; i++)
        {
            Console.WriteLine($"\nПреподаватель {i + 1}:");
            Console.Write("Имя: ");
            string teacherName = Console.ReadLine();

            Console.Write("Возраст: ");
            int teacherAge = int.Parse(Console.ReadLine());

            Console.Write("Кафедра: ");
            string teacherDepartment = Console.ReadLine();

            university.Add(new Teacher { Name = teacherName, Age = teacherAge, Department = teacherDepartment });
        }

        Console.WriteLine("\nВсе люди в университете:");
        foreach (var person in university)
        {
            Console.WriteLine($"- {person.GetDescription()}");
        }
        Console.WriteLine();

        Console.Write("Введите минимальный возраст для фильтрации студентов: ");
        int minAge = int.Parse(Console.ReadLine());
        var studentsOverAge = university.OfType<Student>().Where(s => s.Age > minAge);
        Console.WriteLine($"\nСтуденты старше {minAge} лет:");
        foreach (var student in studentsOverAge)
        {
            Console.WriteLine($"- {student.GetDescription()}");
        }
        Console.WriteLine();

        Console.Write("Введите название кафедры для поиска преподавателей: ");
        string department = Console.ReadLine();
        var teachersFromDepartment = university.OfType<Teacher>().Where(t => t.Department.Equals(department, StringComparison.OrdinalIgnoreCase));
        Console.WriteLine($"\nПреподаватели кафедры {department}:");
        foreach (var teacher in teachersFromDepartment)
        {
            Console.WriteLine($"- {teacher.GetDescription()}");
        }
        Console.WriteLine();

        Console.WriteLine("Загружаем дополнительных студентов...");
        Console.Write("Введите количество студентов для загрузки: ");
        int loadCount = int.Parse(Console.ReadLine());

        Console.Write("Введите время загрузки (в секундах): ");
        int loadDelay = int.Parse(Console.ReadLine());

        var loadedStudents = await LoadStudentsAsync(loadCount, loadDelay);
        Console.WriteLine($"\nЗагружено {loadedStudents.Count} студентов:");

        foreach (var student in loadedStudents.OrderBy(s => s.Name))
        {
            Console.WriteLine($"- {student.Name}, {student.Age} лет");
        }

        Console.WriteLine("\nСортировка людей по имени (лямбда):");
        var sortedPeople = university.OrderBy(p => p.Name);
        foreach (var person in sortedPeople)
        {
            Console.WriteLine($"- {person.Name}");
        }
    }

    static async Task<int> GetDataAsync(int delaySeconds)
    {
        await Task.Delay(delaySeconds * 1000);
        Random rnd = new Random();
        return rnd.Next(1, 1000);
    }

    static async Task<List<Student>> LoadStudentsAsync(int count, int delaySeconds)
    {
        Console.WriteLine($"Идёт загрузка данных ({delaySeconds} секунд)...");
        await Task.Delay(delaySeconds * 1000);

        var students = new List<Student>();
        Random rnd = new Random();

        string[] names = { "Алексей", "Мария", "Дмитрий", "Елена", "Сергей", "Анна", "Иван", "Ольга" };
        string[] groups = { "ИСП-201", "ИСП-202", "ИСП-203", "ПР-301", "ПР-302" };

        for (int i = 0; i < count; i++)
        {
            students.Add(new Student
            {
                Name = names[rnd.Next(names.Length)] + " " + Guid.NewGuid().ToString().Substring(0, 5),
                Age = rnd.Next(17, 25),
                Group = groups[rnd.Next(groups.Length)]
            });
        }

        return students;
    }
}