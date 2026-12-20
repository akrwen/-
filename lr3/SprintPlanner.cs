namespace Lab03_DynamicProgramming;

public enum WorkArea { Frontend, Backend, Database, Testing, Security, DevOps }



public enum TaskStatus { Backlog, InProgress, Completed }



public struct SprintItem
{
    public int Id;
    public string Title;
    public WorkArea Area;
    public TaskStatus Status;
    public int Hours;
    public int Value;

    public SprintItem(int id, string title, WorkArea area, TaskStatus status, int hours, int value)
    {
        Id = id;
        Title = title;
        Area = area;
        Status = status;
        Hours = hours;
        Value = value;
    }

    public override string ToString() =>
        $"ID {Id,2} | {Title,-22} | {Area,-9} | {Status,-10} | {Hours,2} ч | {Value,2} балла";
}



public static class SprintData
{
    public static SprintItem[] CreateInitialTasks() => new SprintItem[]
    {
        new(1,  "Авторизация",        WorkArea.Backend,   TaskStatus.Backlog,    5, 11),
        new(2,  "Главная страница",   WorkArea.Frontend,  TaskStatus.Backlog,    4,  8),
        new(3,  "Индексы базы данных",WorkArea.Database,  TaskStatus.Backlog,    3,  7),
        new(4,  "Логирование",        WorkArea.Backend,   TaskStatus.Backlog,    2,  4),
        new(5,  "API заказов",        WorkArea.Backend,   TaskStatus.Backlog,    7, 14),
        new(6,  "Автотесты API",      WorkArea.Testing,   TaskStatus.Backlog,    6, 12),
        new(7,  "Адаптивная вёрстка", WorkArea.Frontend,  TaskStatus.Backlog,    4,  9),
        new(8,  "Аудит прав доступа", WorkArea.Security,  TaskStatus.Backlog,    6, 13),
        new(9,  "CI сборка",          WorkArea.DevOps,    TaskStatus.Backlog,    3,  6),
        new(10, "Уведомления",        WorkArea.Backend,   TaskStatus.Backlog,    4,  7),
        new(11, "Кэширование",        WorkArea.Backend,   TaskStatus.Backlog,    5, 10),
        new(12, "Тесты интерфейса",   WorkArea.Testing,   TaskStatus.Backlog,    3,  5),
        new(13, "Прототип страницы",  WorkArea.Frontend,  TaskStatus.Completed,  2,  3),
        new(14, "Миграция профиля",   WorkArea.Database,  TaskStatus.Completed,  4,  6),
        new(15, "Документация",       WorkArea.DevOps,    TaskStatus.InProgress, 2,  3),
    };

    public const int availableHours = 18;

  

}



public static class SprintPlanner
{
   
    public static int SolveRecursive(SprintItem[] items, int count, int hours, ref long callCounter)
    {
        callCounter++;
        if (count == 0 || hours == 0)
            return 0;
        SprintItem current = items[count - 1];
        int skip = SolveRecursive(items, count - 1, hours, ref callCounter);
        if (current.Hours > hours)
            return skip;
        int take = current.Value + SolveRecursive(items, count - 1, hours - current.Hours, ref callCounter);
        return Math.Max(skip, take);
    }

  
    public static int SolveMemo(SprintItem[] items, int count, int hours, int?[,] memo, ref long computedStates)
    {
        if (count == 0 || hours == 0)
            return 0;
        if (memo[count, hours].HasValue)
            return memo[count, hours]!.Value;
        computedStates++;
        SprintItem current = items[count - 1];
        int skip = SolveMemo(items, count - 1, hours, memo, ref computedStates);
        int best = skip;
        if (current.Hours <= hours)
        {
            int take = current.Value + SolveMemo(items, count - 1, hours - current.Hours, memo, ref computedStates);
            best = Math.Max(skip, take);
        }
        memo[count, hours] = best;
        return best;
    }

 
    public static int[,] BuildDpTable(SprintItem[] items, int capacity)
    {
        if (capacity < 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        int n = items.Length;
        int[,] dp = new int[n + 1, capacity + 1];
        for (int i = 1; i <= n; i++)
        {
            SprintItem task = items[i - 1];
            if (task.Hours <= 0 || task.Value < 0)
                throw new ArgumentException($"Некорректные данные задачи ID {task.Id}: Hours={task.Hours}, Value={task.Value}.");
            for (int t = 0; t <= capacity; t++)
            {
                dp[i, t] = dp[i - 1, t]; 
                if (task.Hours <= t)
                {
                    int take = dp[i - 1, t - task.Hours] + task.Value; // задача берётся
                    dp[i, t] = Math.Max(dp[i, t], take);
                }
            }
        }
        return dp;
    }

    public static SprintItem[] RestoreTasks(SprintItem[] items, int[,] dp, int capacity)
    {
        SprintItem[] selected = new SprintItem[items.Length];
        int count = 0;
        int time = capacity;
        for (int i = items.Length; i > 0; i--)
        {
            if (dp[i, time] != dp[i - 1, time]) // значение изменилось — задача включена
            {
                SprintItem task = items[i - 1];
                selected[count] = task;
                count++;
                time -= task.Hours;
            }
        }
        Array.Resize(ref selected, count);
        Array.Reverse(selected);
        return selected;
    }

    
    public static SprintItem[] GreedyPlan(SprintItem[] items, int capacity)
    {
        var sorted = (SprintItem[])items.Clone();
        Array.Sort(sorted, (a, b) =>
            ((double)b.Value / b.Hours).CompareTo((double)a.Value / a.Hours));
        var selected = new List<SprintItem>();
        int left = capacity;
        foreach (SprintItem task in sorted)
        {
            if (task.Hours <= left)
            {
                selected.Add(task);
                left -= task.Hours;
            }
        }
        return selected.ToArray();
    }

   
    public static void PrintDpTable(int[,] dp, int maxRows = int.MaxValue, int maxCols = int.MaxValue)
    {
        int rows = Math.Min(dp.GetLength(0), maxRows);
        int cols = Math.Min(dp.GetLength(1), maxCols);
        Console.Write("Задачи\\часы");
        for (int t = 0; t < cols; t++)
            Console.Write($"{t,6}");
        Console.WriteLine();
        for (int i = 0; i < rows; i++)
        {
            Console.Write($"строка {i,2}");
            for (int t = 0; t < cols; t++)
                Console.Write($"{dp[i, t],6}");
            Console.WriteLine();
        }
        if (rows < dp.GetLength(0) || cols < dp.GetLength(1))
            Console.WriteLine("(вывод ограничен; расчётная таблица полная)");
    }
}


public static class PlanPrinter
{
    public static SprintItem[] BacklogOf(SprintItem[] tasks) =>
        Array.FindAll(tasks, item => item.Status == TaskStatus.Backlog);

    public static void PrintTasks(SprintItem[] tasks)
    {
        Console.WriteLine("ID  Название                Область   Статус      Часы  Полезность");
        Console.WriteLine("------------------------------------------------------------------");
        foreach (SprintItem t in tasks)
            Console.WriteLine(t.ToString());
    }

  
    public static (int bestValue, SprintItem[] selected, int[,] table) CalculateAndPrint(SprintItem[] tasks, int availableHours)
    {
        SprintItem[] availableTasks = BacklogOf(tasks);
        Console.WriteLine($"Лимит времени: {availableHours} часов");
        Console.WriteLine($"Доступных задач (статус Backlog): {availableTasks.Length}");
        if (availableTasks.Length == 0 || availableHours == 0)
        {
            Console.WriteLine("Выбранные задачи: нет (план пуст)");
            Console.WriteLine("Максимальная полезность: 0");
            Console.WriteLine("Проверка ограничений: OK");
            return (0, Array.Empty<SprintItem>(), new int[availableTasks.Length + 1, availableHours + 1]);
        }

        int[,] table = SprintPlanner.BuildDpTable(availableTasks, availableHours);
        int bestValue = table[availableTasks.Length, availableHours];
        SprintItem[] selected = SprintPlanner.RestoreTasks(availableTasks, table, availableHours);

        Console.WriteLine("Выбранные задачи:");
        Console.WriteLine("ID  Название                Часы  Полезность");
        Console.WriteLine("--------------------------------------------------");
        foreach (SprintItem t in selected)
            Console.WriteLine($"{t.Id,2}  {t.Title,-22} {t.Hours,3}  {t.Value,6}");

        int usedHours = selected.Sum(t => t.Hours);
        int totalValue = selected.Sum(t => t.Value);
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"Выбрано задач: {selected.Length}");
        Console.WriteLine($"Запланировано часов: {usedHours}");
        Console.WriteLine($"Свободно часов: {availableHours - usedHours}");
        Console.WriteLine($"Максимальная полезность: {totalValue} (DP: {bestValue})");

        Console.WriteLine("Распределение по WorkArea:");
        foreach (var group in selected.GroupBy(t => t.Area).OrderBy(g => g.Key))
            Console.WriteLine($"  {group.Key,-9}: задач {group.Count()}, часов {group.Sum(t => t.Hours)}");

        bool hoursOk = usedHours <= availableHours;
        bool valueOk = totalValue == bestValue;
        bool distinctOk = selected.Select(t => t.Id).Distinct().Count() == selected.Length;
        Console.WriteLine($"Проверка ограничений: {(hoursOk && valueOk && distinctOk ? "OK" : "ОШИБКА")}");
        return (bestValue, selected, table);
    }
}



public static class CorrectnessTests
{
    private static int _passed;
    private static int _failed;

    private static void Check(string name, bool condition)
    {
        if (condition) _passed++;
        else _failed++;
        Console.WriteLine($"  [{(condition ? "OK" : "FAIL")}] {name}");
    }

    public static (int passed, int failed) RunAll()
    {
        _passed = 0;
        _failed = 0;
        Console.WriteLine("Тест 1. Лимит равен 0 -> полезность 0, план пуст");
        {
            SprintItem[] items = { new(1, "A", WorkArea.Backend, TaskStatus.Backlog, 3, 5) };
            int[,] dp = SprintPlanner.BuildDpTable(items, 0);
            var selected = SprintPlanner.RestoreTasks(items, dp, 0);
            Check("dp[n,0] == 0 и план пуст", dp[1, 0] == 0 && selected.Length == 0);
        }

        Console.WriteLine("Тест 2. Нет задач со статусом Backlog -> полезность 0, план пуст");
        {
            SprintItem[] tasks =
            {
                new(1, "Done", WorkArea.Backend, TaskStatus.Completed, 3, 5),
                new(2, "WIP", WorkArea.Backend, TaskStatus.InProgress, 2, 4),
            };
            SprintItem[] availableTasks = PlanPrinter.BacklogOf(tasks);
            Check("Backlog пуст", availableTasks.Length == 0);
        }

        Console.WriteLine("Тест 3. Все задачи длиннее лимита -> пустой план");
        {
            SprintItem[] items =
            {
                new(1, "Long1", WorkArea.Backend, TaskStatus.Backlog, 10, 5),
                new(2, "Long2", WorkArea.Frontend, TaskStatus.Backlog, 8, 9),
            };
            int[,] dp = SprintPlanner.BuildDpTable(items, 5);
            var selected = SprintPlanner.RestoreTasks(items, dp, 5);
            Check("dp[n,5] == 0 и план пуст", dp[2, 5] == 0 && selected.Length == 0);
        }

        Console.WriteLine("Тест 4. Несколько оптимальных наборов -> любой корректный оптимальный");
        {
            SprintItem[] items =
            {
                new(1, "X", WorkArea.Backend, TaskStatus.Backlog, 2, 4),
                new(2, "Y", WorkArea.Backend, TaskStatus.Backlog, 2, 4),
            };
            int[,] dp = SprintPlanner.BuildDpTable(items, 2);
            var selected = SprintPlanner.RestoreTasks(items, dp, 2);
            int value = selected.Sum(t => t.Value);
            int hours = selected.Sum(t => t.Hours);
            Check("восстановленный набор оптимален", value == dp[2, 2] && hours <= 2 && selected.Length == 1);
        }

        Console.WriteLine("Тест 5. Completed не участвуют в планировании");
        {
            SprintItem[] tasks = SprintData.CreateInitialTasks();
            SprintItem[] availableTasks = PlanPrinter.BacklogOf(tasks);
            Check("из 15 задач доступно ровно 12 Backlog",
                tasks.Length == 15 && availableTasks.Length == 12
                && availableTasks.All(t => t.Status == TaskStatus.Backlog));
        }

        Console.WriteLine("Тест 6. Некорректные данные отклоняются");
        {
            bool hoursRejected = false, valueRejected = false, limitRejected = false;
            try
            {
                SprintPlanner.BuildDpTable(new[] { new SprintItem(9, "Bad", WorkArea.Backend, TaskStatus.Backlog, 0, 5) }, 10);
            }
            catch (ArgumentException) { hoursRejected = true; }
            try
            {
                SprintPlanner.BuildDpTable(new[] { new SprintItem(9, "Bad", WorkArea.Backend, TaskStatus.Backlog, 3, -1) }, 10);
            }
            catch (ArgumentException) { valueRejected = true; }
            try
            {
                SprintPlanner.BuildDpTable(Array.Empty<SprintItem>(), -1);
            }
            catch (ArgumentOutOfRangeException) { limitRejected = true; }
            Check("Hours <= 0 отклонено", hoursRejected);
            Check("Value < 0 отклонено", valueRejected);
            Check("отрицательный лимит отклонён", limitRejected);
        }

        Console.WriteLine("Тест 7. Одинаковые данные и лимит -> совпадают результаты всех методов");
        {
            SprintItem[] availableTasks = PlanPrinter.BacklogOf(SprintData.CreateInitialTasks());
            int hours = SprintData.availableHours;
            long calls = 0, states = 0;
            int rec = SprintPlanner.SolveRecursive(availableTasks, availableTasks.Length, hours, ref calls);
            int?[,] memo = new int?[availableTasks.Length + 1, hours + 1];
            int mem = SprintPlanner.SolveMemo(availableTasks, availableTasks.Length, hours, memo, ref states);
            int[,] dp = SprintPlanner.BuildDpTable(availableTasks, hours);
            int bottomUp = dp[availableTasks.Length, hours];
            Check($"рекурсия({rec}) == memo({mem}) == DP({bottomUp})",
                rec == mem && mem == bottomUp);
        }

        Console.WriteLine($"Итого: пройдено {_passed}, не пройдено {_failed}");
        return (_passed, _failed);
    }
}


