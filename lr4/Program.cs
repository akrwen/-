namespace Lab04_DSU;

internal static class Program
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        if (args.Contains("--menu"))
        {
            NetworkLab.RunMenu(); // необязательный интерактивный режим
            return 0;
        }

        Task01_Basic();
        Task02_Composition();
        Task03_Depth();
        Task04_Compression();
        Task05_UnionBySize();
        Task06_UnionByRank();
        Task07_Comparison();
        AccountsTask.Run();
        ConstraintsTask.Run();
        RegionsTask.Run();
        NetworkLab.RunTask12();
        NetworkLab.RunTask13();
        Task14_Tests();
        return 0;
    }

    private static void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }

    // ---------- Задание 1: базовая реализация ----------
    private static void Task01_Basic()
    {
        Header("Задание 1. Базовая реализация DSU");
        var dsu = new DisjointSet(8);
        (int, int)[] ops = { (0, 1), (1, 2), (3, 4), (5, 6), (6, 7) };
        foreach (var (x, y) in ops)
        {
            dsu.Union(x, y);
            Console.Write($"Union({x},{y}): ");
            dsu.PrintParents();
        }
        Console.WriteLine($"Connected(0, 2) = {dsu.Connected(0, 2)}");
        Console.WriteLine($"Connected(0, 4) = {dsu.Connected(0, 4)}");

        for (int i = 1; i < 8; i++) dsu.Union(0, i); // все элементы в одно множество
        Console.WriteLine($"После объединения всех элементов: компонент = {dsu.components}");
        dsu.PrintParents();
        dsu.PrintSets();
    }

    // ---------- Задание 2: состав и количество множеств ----------
    private static void Task02_Composition()
    {
        Header("Задание 2. Состав и количество множеств");
        var dsu = new DisjointSet(8);
        (int, int)[] ops = { (0, 1), (1, 2), (3, 4), (5, 6), (6, 7) };
        foreach (var (x, y) in ops) dsu.Union(x, y);
        dsu.PrintSets();
        Console.WriteLine($"CountSets() (перебор корней, O(n)) = {dsu.CountSets()}");
        Console.WriteLine($"components (счётчик, O(1))         = {dsu.components}");
        bool again = dsu.Union(0, 1);
        Console.WriteLine($"Повторный Union(0,1) выполнен = {again}; компонент = {dsu.components} (не изменилось)");
    }

    // ---------- Задание 3: исследование глубины ----------
    private static void Task03_Depth()
    {
        Header("Задание 3. Исследование глубины (цепочка Union(i+1, i))");
        Console.WriteLine("Каждое Union(i+1, i) подвешивает корень i к i+1, поэтому корень — n-1,");
        Console.WriteLine("а узел 0 оказывается на глубине n-1. GetDepth не сжимает пути.");
        Console.WriteLine("n\tМакс. глубина\tПереходов Find(0)");
        foreach (int n in new[] { 10, 100, 1000 })
        {
            var dsu = new DisjointSet(n);
            for (int i = 0; i < n - 1; i++) dsu.Union(i + 1, i);
            int depth = dsu.GetDepth(0);
            dsu.ResetSteps();
            dsu.Find(0);
            Console.WriteLine($"{n}\t{depth}\t\t{dsu.Steps}");
        }
    }

    // ---------- Задание 4: сжатие путей ----------
    private static void Task04_Compression()
    {
        Header("Задание 4. Сжатие путей");
        var dsu8 = new DisjointSet(8, DsuMode.PathCompression);
        for (int i = 0; i < 7; i++) dsu8.Union(i + 1, i);
        Console.WriteLine("n = 8, до поиска:");
        dsu8.PrintParents();
        dsu8.ResetSteps();
        dsu8.Find(0);
        Console.WriteLine($"Первый Find(0): переходов = {dsu8.Steps}");
        Console.WriteLine("После первого поиска:");
        dsu8.PrintParents();
        dsu8.ResetSteps();
        dsu8.Find(0);
        Console.WriteLine($"Повторный Find(0): переходов = {dsu8.Steps}");

        Console.WriteLine("\nn\tПервый Find(0)\tПовторный Find(0)");
        foreach (int n in new[] { 10, 100, 1000 })
        {
            var dsu = new DisjointSet(n, DsuMode.PathCompression);
            for (int i = 0; i < n - 1; i++) dsu.Union(i + 1, i);
            dsu.ResetSteps(); dsu.Find(0);
            int first = dsu.Steps;
            dsu.ResetSteps(); dsu.Find(0);
            int second = dsu.Steps;
            Console.WriteLine($"{n}\t{first}\t\t{second}");
        }
    }

    // ---------- Задание 5: объединение по размеру ----------
    private static void Task05_UnionBySize()
    {
        Header("Задание 5. Объединение по размеру (Find без сжатия)");
        var dsu = new DisjointSet(8, DsuMode.UnionBySize);
        dsu.Union(0, 1);
        dsu.Union(1, 2);
        dsu.Union(3, 4);
        Console.WriteLine($"Размер группы элемента 0: {dsu.GetSize(0)} (ожидается 3)");
        Console.WriteLine($"Размер группы элемента 4: {dsu.GetSize(4)} (ожидается 2)");
        dsu.Union(0, 3);
        Console.WriteLine($"После Union(0,3) размер группы элемента 4: {dsu.GetSize(4)} (ожидается 5)");
        dsu.PrintSets();
    }

    // ---------- Задание 6: объединение по рангу ----------
    private static void Task06_UnionByRank()
    {
        Header("Задание 6. Объединение по рангу (Find без сжатия)");
        var dsu = new DisjointSet(8, DsuMode.UnionByRank);
        (int, int)[] ops = { (0, 1), (2, 3), (4, 5), (6, 7), (0, 2), (4, 6), (0, 4) };
        foreach (var (x, y) in ops)
        {
            dsu.Union(x, y);
            Console.Write($"Union({x},{y}): ");
            dsu.PrintParents();
            Console.Write("rank:  ");
            for (int i = 0; i < dsu.Count; i++) Console.Write($"{dsu.GetRankRaw(i)} ");
            Console.WriteLine();
        }
        Console.WriteLine("Ранг увеличивается только при объединении деревьев равного ранга.");
    }

    // ---------- Задание 7: сравнение реализаций ----------
    private static void Task07_Comparison()
    {
        Header("Задание 7. Сравнение пяти режимов (n = 1000, цепочка Union(i+1, i))");
        string[] names = { "Basic", "Compression", "Size", "Rank", "Size + Compression" };
        DsuMode[] modes =
        {
            DsuMode.Basic, DsuMode.PathCompression, DsuMode.UnionBySize,
            DsuMode.UnionByRank, DsuMode.SizeAndCompression
        };
        Console.WriteLine("Режим\tГлубина до поиска\tUnion: переходы\tFind: проход 1\tFind: проход 2");
        for (int m = 0; m < modes.Length; m++)
        {
            var dsu = new DisjointSet(1000, modes[m]);
            dsu.ResetSteps();
            for (int i = 0; i < 999; i++) dsu.Union(i + 1, i);
            int unionSteps = dsu.Steps;
            int maxDepth = dsu.GetMaxDepth(); // измерение без изменения parent
            dsu.ResetSteps();
            for (int i = 0; i < 1000; i++) dsu.Find(i);
            int pass1 = dsu.Steps;
            dsu.ResetSteps();
            for (int i = 0; i < 1000; i++) dsu.Find(i);
            int pass2 = dsu.Steps;
            Console.WriteLine($"{names[m]}\t{maxDepth}\t\t{unionSteps}\t\t{pass1}\t\t{pass2}");
        }
        Console.WriteLine("Для дальнейших заданий используется режим SizeAndCompression.");
    }

    // ---------- Задание 14: тестирование ----------
    private static void Task14_Tests()
    {
        Header("Задание 14. Тестирование");
        var results = new List<(string Scenario, string Expected, string Actual, bool Ok)>();

        // 1. Повторный Union
        var d1 = new DisjointSet(8);
        d1.Union(0, 1); d1.Union(1, 2);
        int before = d1.components;
        bool repeated = d1.Union(0, 2);
        results.Add(("Повторный Union", "Число групп неизменно",
            $"Union выполнен = {repeated}, компонент {before} -> {d1.components}",
            !repeated && before == d1.components));

        // 2. Find после сжатия
        var d2 = new DisjointSet(8, DsuMode.PathCompression);
        for (int i = 0; i < 7; i++) d2.Union(i + 1, i);
        int rep1 = d2.Find(0);
        d2.Find(0);
        int rep2 = d2.Find(0);
        results.Add(("Find после сжатия", "Тот же представитель",
            $"представитель {rep1}, повторно {rep2}", rep1 == rep2));

        // 3. Аккаунты с одинаковым именем без общей почты
        Account[] accounts =
        {
            new() { Name = "Иван", Type = AccountType.Personal, Emails = new[] { "x@test.example" } },
            new() { Name = "Иван", Type = AccountType.Work,     Emails = new[] { "y@test.example" } },
        };
        var d3 = AccountsTask.BuildAccountDsu(accounts);
        results.Add(("Одинаковое имя без общей почты", "Разные группы",
            $"Connected(0,1) = {d3.Connected(0, 1)}", !d3.Connected(0, 1)));

        // 4. Противоречивые ограничения
        Constraint[] constraints =
        {
            new() { A = 0, B = 1, Type = Relation.Equal },
            new() { A = 0, B = 1, Type = Relation.NotEqual },
        };
        bool conflictFound = !ConstraintsTask.CheckConstraints(constraints, 2, verbose: false);
        results.Add(("Противоречивые ограничения", "Конфликт обнаружен",
            conflictFound ? "конфликт обнаружен" : "конфликта нет", conflictFound));

        // 5. Пустая матрица
        int emptyRegions = RegionsTask.CountRegions(new int[3, 4]);
        results.Add(("Пустая матрица", "0 областей", $"{emptyRegions} областей", emptyRegions == 0));

        // 6. Повторная активация
        var act = RegionsTask.RepeatActivation();
        results.Add(("Повторная активация", "Число областей неизменно",
            $"областей {act.RegionsAfter}, неизменно = {act.Unchanged}", act.Unchanged));

        // 7. Отключение моста сети
        var links = (NetworkLink[])NetworkLab.links.Clone();
        NetworkLab.SetStatus(links, 2, 3, LinkStatus.Active);
        NetworkLab.SetStatus(links, 5, 6, LinkStatus.Active);
        int compsOne = NetworkLab.BuildDsu(links).components;
        NetworkLab.SetStatus(links, 2, 3, LinkStatus.Disabled);
        int compsTwo = NetworkLab.BuildDsu(links).components;
        results.Add(("Отключение моста сети", "После перестроения группы разделены",
            $"компонент {compsOne} -> {compsTwo} после перестроения", compsOne == 1 && compsTwo == 2));

        // 8. Исходный остов
        var kr = NetworkLab.Kruskal((NetworkLink[])NetworkLab.links.Clone(), "test", printEdges: false);
        results.Add(("Исходный остов", "7 рёбер, вес 23",
            $"{kr.Edges} рёбер, вес {kr.Total}", kr.Edges == 7 && kr.Total == 23));

        
        // 9. components совпадает с CountSets() после серии объединений
        var d9 = new DisjointSet(8);
        d9.Union(0, 1);
        d9.Union(1, 2);
        results.Add(("Собственный 1: components == CountSets()", "Значения совпадают",
            $"components = {d9.components}, CountSets = {d9.CountSets()}", d9.components == d9.CountSets()));

        // 10. размер группы после трёх объединений
        var d10 = new DisjointSet(8, DsuMode.UnionBySize);
        d10.Union(0, 1); d10.Union(2, 3); d10.Union(0, 2);
        results.Add(("Собственный 2: размер группы", "Размер 4",
            $"Размер группы элемента 3 = {d10.GetSize(3)}", d10.GetSize(3) == 4));

        Console.WriteLine("Сценарий\tОжидаемый результат\tФакт\tСтатус");
        foreach (var (scenario, expected, actual, ok) in results)
            Console.WriteLine($"{scenario}\t{expected}\t{actual}\t{(ok ? "OK" : "FAIL")}");
        Console.WriteLine($"Пройдено тестов: {results.Count(r => r.Ok)} из {results.Count}");
    }

}

