namespace lr1;

public enum ClassType { Lecture, Practice, Lab, Exam }

public struct ClassRoomItem
{
    public string Discipline;
    public int Start;
    public int Finish;
    public ClassType Type;
    public int Students;
    public int Duration => Finish - Start;
}

public static class SchedulerTask
{
    private const int ExamFreeMinutes = 60;

    private static ClassRoomItem[] Items() => new[]
    {
        new ClassRoomItem { Discipline = "Введение в специальность", Start = 540, Finish = 660, Type = ClassType.Lecture, Students = 200 },
        new ClassRoomItem { Discipline = "Физика", Start = 570, Finish = 600, Type = ClassType.Practice, Students = 20 },
        new ClassRoomItem { Discipline = "История", Start = 600, Finish = 660, Type = ClassType.Lecture, Students = 150 },
        new ClassRoomItem { Discipline = "Философия", Start = 660, Finish = 720, Type = ClassType.Practice, Students = 35 },
        new ClassRoomItem { Discipline = "Программирование", Start = 690, Finish = 780, Type = ClassType.Lab, Students = 25 },
        new ClassRoomItem { Discipline = "Базы данных", Start = 720, Finish = 810, Type = ClassType.Lecture, Students = 100 },
        new ClassRoomItem { Discipline = "Алгоритмы", Start = 810, Finish = 900, Type = ClassType.Practice, Students = 28 },
        new ClassRoomItem { Discipline = "Операционные системы", Start = 840, Finish = 930, Type = ClassType.Lecture, Students = 90 },
        new ClassRoomItem { Discipline = "Компьютерные сети", Start = 930, Finish = 1020, Type = ClassType.Lab, Students = 22 },
        new ClassRoomItem { Discipline = "Математика", Start = 960, Finish = 1080, Type = ClassType.Exam, Students = 110 },
        new ClassRoomItem { Discipline = "Английский язык", Start = 1020, Finish = 1110, Type = ClassType.Practice, Students = 20 },
        new ClassRoomItem { Discipline = "Экзамен по физике", Start = 1110, Finish = 1200, Type = ClassType.Exam, Students = 95 },
        new ClassRoomItem { Discipline = "Линейная алгебра", Start = 1230, Finish = 1320, Type = ClassType.Lecture, Students = 80 },
        new ClassRoomItem { Discipline = "Информатика", Start = 1320, Finish = 1410, Type = ClassType.Lecture, Students = 60 },
        new ClassRoomItem { Discipline = "Алгебра", Start = 750, Finish = 840, Type = ClassType.Lab, Students = 24 },
        new ClassRoomItem { Discipline = "Теория вероятностей", Start = 900, Finish = 990, Type = ClassType.Practice, Students = 26 }
    };

    public static void Run()
    {
        Console.WriteLine("\n=== Основное задание. Вариант 1 «Аудитория университета» ===");
        ClassRoomItem[] items = Items();
        Console.WriteLine($"Исходных занятий: {items.Length}");

        var finish = RunStrategy("Finish → min", items, true, false);
        var start = RunStrategy("Start → min", items, false, false);
        var finishExam = RunStrategy("Finish → min, после Exam +1 час", items, true, true);
        var startExam = RunStrategy("Start → min, после Exam +1 час", items, false, true);

        Console.WriteLine("\n=== Сравнение стратегий ===");
        Console.WriteLine($"Без условия: Finish = {finish.Count}, Start = {start.Count}");
        Console.WriteLine($"С условием: Finish = {finishExam.Count}, Start = {startExam.Count}");
        Console.WriteLine("Предпочтительна стратегия Finish → min: она максимизирует количество занятий.");
        Console.WriteLine("Сложность: O(n log n) из-за сортировки.");
        Counterexample();
    }

    private static List<ClassRoomItem> RunStrategy(string title, ClassRoomItem[] source, bool byFinish, bool examConstraint)
    {
        Console.WriteLine($"\n--- {title} ---");
        var items = (ClassRoomItem[])source.Clone();
        Array.Sort(items, byFinish
            ? (a, b) => a.Finish != b.Finish ? a.Finish.CompareTo(b.Finish) : a.Start.CompareTo(b.Start)
            : (a, b) => a.Start != b.Start ? a.Start.CompareTo(b.Start) : a.Finish.CompareTo(b.Finish));

        var chosen = new List<ClassRoomItem>();
        ClassRoomItem? last = null;
        foreach (var item in items)
        {
            bool free = last == null || item.Start >= FreeFrom(last.Value, examConstraint);
            if (free)
            {
                chosen.Add(item);
                last = item;
            }
            Console.WriteLine($"{item.Discipline}: {(free ? "принято" : "отклонено")}");
        }
        Console.WriteLine($"Итого выбрано: {chosen.Count}");
        return chosen;
    }

    private static int FreeFrom(ClassRoomItem last, bool examConstraint) =>
        last.Finish + (examConstraint && last.Type == ClassType.Exam ? ExamFreeMinutes : 0);

    private static void Counterexample()
    {
        Console.WriteLine("\n=== Контрпример из 5 объектов ===");
        ClassRoomItem[] items =
        {
            new ClassRoomItem { Discipline = "A", Start = 540, Finish = 720, Type = ClassType.Lecture, Students = 100 },
            new ClassRoomItem { Discipline = "B", Start = 570, Finish = 600, Type = ClassType.Lecture, Students = 20 },
            new ClassRoomItem { Discipline = "C", Start = 600, Finish = 630, Type = ClassType.Lecture, Students = 20 },
            new ClassRoomItem { Discipline = "D", Start = 630, Finish = 660, Type = ClassType.Lecture, Students = 20 },
            new ClassRoomItem { Discipline = "E", Start = 660, Finish = 690, Type = ClassType.Lecture, Students = 20 }
        };
        var finish = RunStrategy("Finish → min", items, true, false);
        var start = RunStrategy("Start → min", items, false, false);
        Console.WriteLine($"Finish выбрал {finish.Count}, Start выбрал {start.Count}.");
    }
}
