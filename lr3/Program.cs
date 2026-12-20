namespace Lab03_DynamicProgramming;

public static class DemoRunner
{
    public static void Run()
    {
        Console.WriteLine("======================================================");
        Console.WriteLine(" ЛАБОРАТОРНАЯ РАБОТА №3. ДИНАМИЧЕСКОЕ ПРОГРАММИРОВАНИЕ");
        Console.WriteLine(" Демо-режим (шаги 1-9). Для меню: dotnet run -- menu");
        Console.WriteLine("======================================================");
        Console.WriteLine();

        Step1_FillArray();
        Step2_Recursive();
        Step3_Memoization();
        Step4_BottomUp();
        Step5_Restore();
        Step6_PrintTable();
        Step7_GreedyComparison();
        Step8_Correctness();
        Step9_MatrixPath();

        Console.WriteLine();
        Console.WriteLine("Демо-режим завершён.");
    }

   
    private static void Step1_FillArray()
    {
        Console.WriteLine("--- Шаг 1. Формирование исходного массива структур ---");
        SprintItem[] tasks = SprintData.CreateInitialTasks();
        PlanPrinter.PrintTasks(tasks);
        Console.WriteLine();
        SprintItem[] availableTasks = PlanPrinter.BacklogOf(tasks);
        Console.WriteLine($"Всего задач: {tasks.Length}; доступных для планирования (Backlog): {availableTasks.Length}");
        Console.WriteLine("Статус Completed/InProgress исключает задачу из повторного планирования.");
        Console.WriteLine();
    }

    private static void Step2_Recursive()
    {
        Console.WriteLine("--- Шаг 2. Простое рекурсивное решение (полный перебор) ---");
        SprintItem[] abcd =
        {
            new(1, "A", WorkArea.Backend, TaskStatus.Backlog, 3, 5),
            new(2, "B", WorkArea.Backend, TaskStatus.Backlog, 4, 6),
            new(3, "C", WorkArea.Backend, TaskStatus.Backlog, 5, 9),
            new(4, "D", WorkArea.Backend, TaskStatus.Backlog, 2, 4),
        };
        long calls = 0;
        int small = SprintPlanner.SolveRecursive(abcd, abcd.Length, 7, ref calls);
        Console.WriteLine($"Пример A(3ч,5), B(4ч,6), C(5ч,9), D(2ч,4), лимит 7: результат {small} (ожидается 13), вызовов: {calls}");

        SprintItem[] availableTasks = PlanPrinter.BacklogOf(SprintData.CreateInitialTasks());
        int availableHours = SprintData.availableHours;
        Console.WriteLine($"Рост числа вызовов при увеличении числа задач (лимит {availableHours} ч):");
        foreach (int n in new[] { 6, 8, 10, 12 })
        {
            calls = 0;
            SprintItem[] part = availableTasks.Take(n).ToArray();
            int result = SprintPlanner.SolveRecursive(part, part.Length, availableHours, ref calls);
            Console.WriteLine($"  задач {n,2}: результат {result,3}, вызовов {calls}");
        }
        Console.WriteLine();
    }


    private static void Step3_Memoization()
    {
        Console.WriteLine("--- Шаг 3. Мемоизация (top-down) ---");
        SprintItem[] availableTasks = PlanPrinter.BacklogOf(SprintData.CreateInitialTasks());
        int availableHours = SprintData.availableHours;
        long calls = 0, states = 0;
        int recursiveResult = SprintPlanner.SolveRecursive(availableTasks, availableTasks.Length, availableHours, ref calls);
        int?[,] memo = new int?[availableTasks.Length + 1, availableHours + 1];
        int memoResult = SprintPlanner.SolveMemo(availableTasks, availableTasks.Length, availableHours, memo, ref states);
        Console.WriteLine($"Рекурсия без мемоизации: результат {recursiveResult}, вызовов {calls}");
        Console.WriteLine($"Мемоизация:            результат {memoResult}, вычислено состояний {states}");
        Console.WriteLine($"Ускорение по числу вычислений: в {(double)calls / states:F1} раза меньше");
        Console.WriteLine();
    }

   
    private static void Step4_BottomUp()
    {
        Console.WriteLine("--- Шаг 4. Табличное динамическое программирование (bottom-up) ---");
        SprintItem[] availableTasks = PlanPrinter.BacklogOf(SprintData.CreateInitialTasks());
        int availableHours = SprintData.availableHours;
        int[,] table = SprintPlanner.BuildDpTable(availableTasks, availableHours);
        Console.WriteLine($"Размер таблицы: {table.GetLength(0)} x {table.GetLength(1)}");
        Console.WriteLine($"Максимальная полезность DP[{availableTasks.Length},{availableHours}] = {table[availableTasks.Length, availableHours]}");
        Console.WriteLine();
    }


    private static void Step5_Restore()
    {
        Console.WriteLine("--- Шаг 5. Восстановление оптимального набора ---");
        SprintItem[] tasks = SprintData.CreateInitialTasks();
        PlanPrinter.CalculateAndPrint(tasks, SprintData.availableHours);
        Console.WriteLine();
    }


    private static void Step6_PrintTable()
    {
        Console.WriteLine("--- Шаг 6. Вывод таблицы динамического программирования ---");
        SprintItem[] abcd =
        {
            new(1, "A", WorkArea.Backend, TaskStatus.Backlog, 3, 5),
            new(2, "B", WorkArea.Backend, TaskStatus.Backlog, 4, 6),
            new(3, "C", WorkArea.Backend, TaskStatus.Backlog, 5, 9),
            new(4, "D", WorkArea.Backend, TaskStatus.Backlog, 2, 4),
        };
        Console.WriteLine("Учебный пример A,B,C,D, лимит 7 (совпадает с таблицей из методички, ответ 13):");
        SprintPlanner.PrintDpTable(SprintPlanner.BuildDpTable(abcd, 7));
        Console.WriteLine();
        SprintItem[] availableTasks = PlanPrinter.BacklogOf(SprintData.CreateInitialTasks());
        Console.WriteLine($"Основная таблица ({availableTasks.Length} задач, лимит {SprintData.availableHours}):");
        SprintPlanner.PrintDpTable(SprintPlanner.BuildDpTable(availableTasks, SprintData.availableHours));
        Console.WriteLine();
    }


    private static void Step7_GreedyComparison()
    {
        Console.WriteLine("--- Шаг 7. Сравнение с жадным алгоритмом ---");
        SprintItem[] availableTasks = PlanPrinter.BacklogOf(SprintData.CreateInitialTasks());
        int availableHours = SprintData.availableHours;
        int[,] dp = SprintPlanner.BuildDpTable(availableTasks, availableHours);
        int bestValue = dp[availableTasks.Length, availableHours];
        SprintItem[] greedy = SprintPlanner.GreedyPlan(availableTasks, availableHours);
        Console.WriteLine($"Основной набор (лимит {availableHours} ч): DP = {bestValue}, жадный = {greedy.Sum(t => t.Value)}");
        Console.WriteLine("Жадный выбор: " + string.Join(", ", greedy.Select(t => $"{t.Title} ({t.Hours}ч/{t.Value})")));
        Console.WriteLine();

        Console.WriteLine("Контрольный пример из методички: A(10ч,60), B(20ч,100), C(30ч,120), лимит 50:");
        SprintItem[] abc =
        {
            new(1, "A", WorkArea.Backend, TaskStatus.Backlog, 10, 60),
            new(2, "B", WorkArea.Backend, TaskStatus.Backlog, 20, 100),
            new(3, "C", WorkArea.Backend, TaskStatus.Backlog, 30, 120),
        };
        int[,] abcDp = SprintPlanner.BuildDpTable(abc, 50);
        SprintItem[] abcGreedy = SprintPlanner.GreedyPlan(abc, 50);
        Console.WriteLine($"  Жадный по полезности/час: {abcGreedy.Sum(t => t.Value)} (выбор: {string.Join(", ", abcGreedy.Select(t => t.Title))})");
        Console.WriteLine($"  Динамическое программирование: {abcDp[3, 50]} (оптимум: B + C = 50 ч, 220 баллов)");
        Console.WriteLine("Жадный алгоритм берёт локально выгодные задачи и не пересматривает выбор.");
        Console.WriteLine();
    }

  
    private static void Step8_Correctness()
    {
        Console.WriteLine("--- Шаг 8. Проверка корректности вычислений ---");
        CorrectnessTests.RunAll();
        Console.WriteLine();
    }

    private static void Step9_MatrixPath()
    {
        Console.WriteLine("--- Шаг 9. Путь минимальной стоимости в матрице ---");
        int[,] cost = MatrixPath.CreateCostMatrix();
        Console.WriteLine("Матрица стоимостей:");
        MatrixPath.PrintMatrix(cost);
        int[,] dp = MatrixPath.FindMinPath(cost);
        Console.WriteLine("DP-таблица минимальных стоимостей:");
        MatrixPath.PrintDp(dp);
        var path = MatrixPath.RestorePath(dp);
        MatrixPath.PrintPath(cost, path);
        Console.WriteLine($"DP[{cost.GetLength(0) - 1},{cost.GetLength(1) - 1}] = {dp[3, 3]} (ожидается 9)");
        Console.WriteLine();

        Console.WriteLine("Изменяем стоимости двух клеток: (0,1): 3 -> 1 и (2,0): 4 -> 1");
        cost[0, 1] = 1;
        cost[2, 0] = 1;
        Console.WriteLine("Новая матрица:");
        MatrixPath.PrintMatrix(cost);
        int[,] dp2 = MatrixPath.FindMinPath(cost);
        Console.WriteLine("Новая DP-таблица:");
        MatrixPath.PrintDp(dp2);
        var path2 = MatrixPath.RestorePath(dp2);
        MatrixPath.PrintPath(cost, path2);
        Console.WriteLine();
    }
}


public static class MenuRunner
{
    private static SprintItem[] tasks = SprintData.CreateInitialTasks();
    private static int availableHours = SprintData.availableHours;
    private static int[,] cost = MatrixPath.CreateCostMatrix();

    public static void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=============== ПЛАНИРОВЩИК СПРИНТА ===============");
            Console.WriteLine("1. Показать все задачи");
            Console.WriteLine("2. Добавить задачу");
            Console.WriteLine("3. Изменить задачу");
            Console.WriteLine("4. Удалить задачу");
            Console.WriteLine("5. Установить лимит времени");
            Console.WriteLine("6. Рассчитать оптимальный план (DP)");
            Console.WriteLine("7. Показать таблицу DP");
            Console.WriteLine("8. Сравнить с жадным алгоритмом");
            Console.WriteLine("9. Найти маршрут минимальной стоимости");
            Console.WriteLine("10. Проверить корректность вычислений");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");
            string? input = Console.ReadLine();
            if (input == null)
                return;
            switch (input.Trim())
            {
                case "1": ShowTasks(); break;
                case "2": AddTask(); break;
                case "3": EditTask(); break;
                case "4": DeleteTask(); break;
                case "5": SetLimit(); break;
                case "6": CalculatePlan(); break;
                case "7": ShowTable(); break;
                case "8": CompareGreedy(); break;
                case "9": FindRoute(); break;
                case "10": CorrectnessTests.RunAll(); break;
                case "0": Console.WriteLine("До свидания!"); return;
                default: Console.WriteLine("Неизвестная команда."); break;
            }
        }
    }

    private static void ShowTasks()
    {
        PlanPrinter.PrintTasks(tasks);
        Console.WriteLine($"Лимит времени: {availableHours} ч. Всего задач: {tasks.Length}.");
    }

    private static void AddTask()
    {
        Console.WriteLine("Добавление задачи:");
        int id = ReadInt("Уникальный ID: ");
        if (tasks.Any(t => t.Id == id))
        {
            Console.WriteLine("Ошибка: задача с таким ID уже существует.");
            return;
        }
        string title = ReadText("Название: ");
        WorkArea area = ReadEnum<WorkArea>("Направление");
        TaskStatus status = ReadEnum<TaskStatus>("Статус");
        int hours = ReadInt("Трудоёмкость (положительное число часов): ");
        if (hours <= 0)
        {
            Console.WriteLine("Ошибка: трудоёмкость должна быть положительной.");
            return;
        }
        int value = ReadInt("Полезность (неотрицательное число): ");
        if (value < 0)
        {
            Console.WriteLine("Ошибка: полезность не может быть отрицательной.");
            return;
        }
        var newItem = new SprintItem(id, title, area, status, hours, value);
        Array.Resize(ref tasks, tasks.Length + 1);
        tasks[tasks.Length - 1] = newItem;
        Console.WriteLine("Задача добавлена. Прежний план нужно пересчитать (пункт 6).");
    }

    private static void EditTask()
    {
        int id = ReadInt("ID изменяемой задачи: ");
        int index = Array.FindIndex(tasks, t => t.Id == id);
        if (index < 0)
        {
            Console.WriteLine("Задача с таким ID не найдена.");
            return;
        }
        SprintItem current = tasks[index];
        Console.WriteLine($"Текущие данные: {current}");
        string title = ReadText($"Название [{current.Title}]: ");
        if (title.Length == 0) title = current.Title;
        WorkArea area = ReadEnum<WorkArea>($"Направление [{current.Area}]", current.Area);
        TaskStatus status = ReadEnum<TaskStatus>($"Статус [{current.Status}]", current.Status);
        int hours = ReadInt($"Часы [{current.Hours}]: ", current.Hours);
        int value = ReadInt($"Полезность [{current.Value}]: ", current.Value);
        if (hours <= 0 || value < 0)
        {
            Console.WriteLine("Ошибка: Hours должно быть > 0, Value >= 0. Изменения не применены.");
            return;
        }
        tasks[index] = new SprintItem(id, title, area, status, hours, value);
        Console.WriteLine("Задача изменена. Прежний план нужно пересчитать (пункт 6).");
    }

    private static void DeleteTask()
    {
        int id = ReadInt("ID удаляемой задачи: ");
        int index = Array.FindIndex(tasks, t => t.Id == id);
        if (index < 0)
        {
            Console.WriteLine("Задача с таким ID не найдена.");
            return;
        }
        tasks = tasks.Where((_, i) => i != index).ToArray();
        Console.WriteLine("Задача удалена. Прежний план нужно пересчитать (пункт 6).");
    }

    private static void SetLimit()
    {
        int hours = ReadInt($"Новый лимит времени (сейчас {availableHours}): ");
        if (hours < 0)
        {
            Console.WriteLine("Ошибка: лимит не может быть отрицательным.");
            return;
        }
        availableHours = hours;
        Console.WriteLine($"Лимит установлен: {availableHours} ч.");
    }

    private static void CalculatePlan()
    {
        Console.WriteLine("РАСЧЁТ ПЛАНА СПРИНТА");
        PlanPrinter.CalculateAndPrint(tasks, availableHours);
    }

    private static void ShowTable()
    {
        SprintItem[] availableTasks = PlanPrinter.BacklogOf(tasks);
        if (availableTasks.Length == 0)
        {
            Console.WriteLine("Нет задач со статусом Backlog.");
            return;
        }
        int[,] table = SprintPlanner.BuildDpTable(availableTasks, availableHours);
        Console.WriteLine($"DP-таблица: {availableTasks.Length} задач, лимит {availableHours} ч.");
        SprintPlanner.PrintDpTable(table);
    }

    private static void CompareGreedy()
    {
        SprintItem[] availableTasks = PlanPrinter.BacklogOf(tasks);
        if (availableTasks.Length == 0)
        {
            Console.WriteLine("Нет задач со статусом Backlog.");
            return;
        }
        int[,] dp = SprintPlanner.BuildDpTable(availableTasks, availableHours);
        int bestValue = dp[availableTasks.Length, availableHours];
        SprintItem[] greedy = SprintPlanner.GreedyPlan(availableTasks, availableHours);
        int greedyValue = greedy.Sum(t => t.Value);
        Console.WriteLine($"Лимит: {availableHours} ч, доступных задач: {availableTasks.Length}");
        Console.WriteLine($"Динамическое программирование: {bestValue}");
        Console.WriteLine($"Жадный по полезности/час:      {greedyValue}");
        Console.WriteLine("Жадный выбор: " + (greedy.Length == 0
            ? "(пусто)"
            : string.Join(", ", greedy.Select(t => $"{t.Title} ({t.Hours}ч/{t.Value})"))));
    }

    private static void FindRoute()
    {
        Console.WriteLine("Матрица стоимостей:");
        MatrixPath.PrintMatrix(cost);
        int[,] dp = MatrixPath.FindMinPath(cost);
        Console.WriteLine("DP-таблица:");
        MatrixPath.PrintDp(dp);
        var path = MatrixPath.RestorePath(dp);
        MatrixPath.PrintPath(cost, path);
        Console.WriteLine("Изменить стоимости клеток? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLowerInvariant() == "y")
        {
            int r1 = ReadInt("Строка первой клетки: ");
            int c1 = ReadInt("Столбец первой клетки: ");
            int v1 = ReadInt("Новая стоимость: ");
            int r2 = ReadInt("Строка второй клетки: ");
            int c2 = ReadInt("Столбец второй клетки: ");
            int v2 = ReadInt("Новая стоимость: ");
            if (r1 < 0 || r1 >= cost.GetLength(0) || c1 < 0 || c1 >= cost.GetLength(1)
                || r2 < 0 || r2 >= cost.GetLength(0) || c2 < 0 || c2 >= cost.GetLength(1)
                || v1 <= 0 || v2 <= 0)
            {
                Console.WriteLine("Ошибка: некорректные координаты или стоимости.");
                return;
            }
            cost[r1, c1] = v1;
            cost[r2, c2] = v2;
            Console.WriteLine("Матрица изменена. Новый маршрут:");
            int[,] dp2 = MatrixPath.FindMinPath(cost);
            MatrixPath.PrintDp(dp2);
            MatrixPath.PrintPath(cost, MatrixPath.RestorePath(dp2));
        }
    }

    private static int ReadInt(string prompt, int? defaultValue = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
                return defaultValue ?? 0;
            if (int.TryParse(input.Trim(), out int value))
                return value;
            if (input.Trim().Length == 0 && defaultValue.HasValue)
                return defaultValue.Value;
            Console.WriteLine("Введите целое число.");
        }
    }

    private static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static TEnum ReadEnum<TEnum>(string name, TEnum? defaultValue = null) where TEnum : struct, Enum
    {
        string[] names = Enum.GetNames<TEnum>();
        while (true)
        {
            Console.WriteLine($"{name}:");
            for (int i = 0; i < names.Length; i++)
                Console.WriteLine($"  {i + 1}. {names[i]}");
            Console.Write("Выберите номер: ");
            string? input = Console.ReadLine();
            if (input == null)
                return defaultValue ?? Enum.Parse<TEnum>(names[0]);
            if (int.TryParse(input.Trim(), out int number) && number >= 1 && number <= names.Length)
                return Enum.Parse<TEnum>(names[number - 1]);
            if (input.Trim().Length == 0 && defaultValue.HasValue)
                return defaultValue.Value;
            Console.WriteLine("Некорректный номер.");
        }
    }
}

public static class Program
{
    
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        bool menuMode = args.Any(a => a.Equals("menu", StringComparison.OrdinalIgnoreCase));

        if (menuMode)
            MenuRunner.Run();
        else
            DemoRunner.Run();
    }
}
