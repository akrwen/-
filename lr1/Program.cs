namespace Lab02_RedBlackTree;

public static class DemoRunner
{
    private static Service MakeService(int id) => new()
    {
        Id = id,
        Name = $"Service{id}",
        Type = ServiceType.System,
        Priority = 1,
        ActiveUsers = 0
    };

    private static RedBlackTree BuildTree(IEnumerable<int> keys)
    {
        var tree = new RedBlackTree();
        foreach (int key in keys) tree.Insert(MakeService(key));
        return tree;
    }

    private static void PrintValidation(RedBlackTree tree)
    {
        var errors = tree.Validate();
        if (errors.Count == 0) Console.WriteLine("RBT validation: OK");
        else foreach (var e in errors) Console.WriteLine("RBT validation: ERROR - " + e);
    }

    private static void Header(string text)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 70));
        Console.WriteLine(text);
        Console.WriteLine(new string('=', 70));
    }

    public static void Run()
    {
        Console.WriteLine("Лабораторная работа №2. Алгоритм красно-чёрного дерева (демо-режим)");
        Console.WriteLine("Для интерактивного меню запустите: dotnet run -- menu");

        Task05_FixCases();
        Task06_07_Traversals();
        Task08_Search();
        Task10_InitialData();
        Task11_Delete();
        Task12_Trace();
        Task13_Compare();
        Task14_Experiments();
        Task15_ValidateAfterOps();
    }

    // Задание 5. Случаи LL, RR, LR, RL при вставке.
    private static void Task05_FixCases()
    {
        Header("Задание 5. Случаи балансировки при вставке (LL, RR, LR, RL)");
        (string name, int[] keys)[] cases =
        {
            ("LL (30, 20, 10)", new[] { 30, 20, 10 }),
            ("RR (10, 20, 30)", new[] { 10, 20, 30 }),
            ("LR (30, 10, 20)", new[] { 30, 10, 20 }),
            ("RL (10, 30, 20)", new[] { 10, 30, 20 }),
        };
        foreach (var (name, keys) in cases)
        {
            Console.WriteLine($"\nСлучай {name}");
            var tree = new RedBlackTree();
            tree.SetTrace(true);
            foreach (int k in keys)
            {
                tree.Insert(MakeService(k));
                Console.WriteLine($"Дерево после вставки {k}:");
                tree.PrintTree();
            }
            tree.SetTrace(false);
            Console.WriteLine("Итоговый in-order: " + tree.InOrderString());
            PrintValidation(tree);
        }
    }

    // Задания 6 и 7. Вывод дерева и обходы.
    private static void Task06_07_Traversals()
    {
        Header("Задания 6-7. Вывод дерева и обходы");
        var tree = BuildTree(ServiceData.services.Select(s => s.Id));
        Console.WriteLine("Структура дерева (повёрнутый вид, справа — правое поддерево):");
        tree.PrintTree();
        Console.WriteLine();
        Console.WriteLine("In-order   (Left-Root-Right): " + tree.InOrderString());
        Console.WriteLine("Pre-order  (Root-Left-Right): " + tree.PreOrderString());
        Console.WriteLine("Post-order (Left-Right-Root): " + tree.PostOrderString());
        var inOrder = tree.InOrderNodes();
        bool sorted = inOrder.Select(n => n.Data.Id).SequenceEqual(inOrder.Select(n => n.Data.Id).OrderBy(x => x));
        Console.WriteLine($"In-order даёт отсортированные ключи: {(sorted ? "да" : "нет")}");
    }

    // Задание 8. Поиск с путём и числом сравнений.
    private static void Task08_Search()
    {
        Header("Задание 8. Поиск элемента");
        var tree = BuildTree(ServiceData.services.Select(s => s.Id));
        int[] existing = { 45, 80, 15 };
        int[] missing = { 57, 33 }; // отсутствуют в наборе
        foreach (int key in existing.Concat(missing))
        {
            Node? found = tree.Search(key, out int comparisons, out string path);
            Console.WriteLine($"Поиск ключа {key}:");
            Console.WriteLine("  Путь: " + path);
            if (found != null)
                Console.WriteLine($"  Элемент найден. Сравнений: {comparisons}, цвет: {found.Color}, глубина: {tree.DepthOf(found)}");
            else
                Console.WriteLine($"  Элемент не найден. Сравнений: {comparisons}");
        }
    }

    // Задание 10. Собственный набор данных и случаи балансировки на нём.
    private static void Task10_InitialData()
    {
        Header("Задание 10. Собственный набор данных (18 объектов)");
        Console.WriteLine("Исходный массив сервисов:");
        foreach (var s in ServiceData.services) Console.WriteLine("  " + s);
        var tree = new RedBlackTree();
        foreach (var s in ServiceData.services) tree.Insert(s);
        Console.WriteLine();
        Console.WriteLine($"Случаи балансировки при построении: LL={tree.CasesLL}, RR={tree.CasesRR}, " +
                          $"LR={tree.CasesLR}, RL={tree.CasesRL}, перекрашивания={tree.CasesRecolor}");
        Console.WriteLine("Дерево после всех вставок:");
        tree.PrintTree();
        PrintValidation(tree);
    }

    // Задание 11. Удаление: лист, один потомок, два потомка.
    private static void Task11_Delete()
    {
        Header("Задание 11. Удаление элемента");
        var tree = BuildTree(ServiceData.services.Select(s => s.Id));
        var nodes = tree.InOrderNodes();

        Node? leaf = nodes.FirstOrDefault(n => n.Left == null && n.Right == null && n.Color == Color.Black)
                     ?? nodes.FirstOrDefault(n => n.Left == null && n.Right == null);
        Node? oneChild = nodes.FirstOrDefault(n => (n.Left == null) != (n.Right == null) && n.Color == Color.Black)
                         ?? nodes.FirstOrDefault(n => (n.Left == null) != (n.Right == null));
        Node? twoChildren = nodes.FirstOrDefault(n => n.Left != null && n.Right != null && n.Color == Color.Black)
                            ?? nodes.FirstOrDefault(n => n.Left != null && n.Right != null);

        (string title, Node? node)[] ops =
        {
            ("1. Удаление листа", leaf),
            ("2. Удаление узла с одним потомком", oneChild),
            ("3. Удаление узла с двумя потомками", twoChildren),
        };
        foreach (var (title, node) in ops)
        {
            Console.WriteLine($"\n{title}");
            if (node == null) { Console.WriteLine("  Подходящий узел не найден."); continue; }
            Console.WriteLine($"  Удаляем узел {node.Data.Id} (цвет {node.Color}), детей: " +
                              $"{(node.Left == null ? 0 : 1) + (node.Right == null ? 0 : 1)}");
            tree.Remove(node.Data.Id);
            Console.WriteLine("  Дерево после удаления:");
            tree.PrintTree();
            PrintValidation(tree);
        }
        Console.WriteLine($"\nОсталось узлов: {tree.Count}");
    }

    // Задание 12. Трассировка операций.
    private static void Task12_Trace()
    {
        Header("Задание 12. Трассировка операций");
        var tree = new RedBlackTree();
        tree.SetTrace(true);
        foreach (int k in new[] { 35, 50, 60, 42, 47, 21 })
        {
            Console.WriteLine();
            tree.Insert(MakeService(k));
        }
        Console.WriteLine();
        tree.Remove(50);
        tree.SetTrace(false);
        Console.WriteLine();
        Console.WriteLine("Дерево после трассируемых операций:");
        tree.PrintTree();
        PrintValidation(tree);
    }

    // Задание 13. Сравнение BST и RBT на одних данных.
    private static void Task13_Compare()
    {
        Header("Задание 13. Сравнение красно-чёрного дерева с обычным BST");
        int[] keys = ServiceData.services.Select(s => s.Id).ToArray();
        var bst = new BinarySearchTree();
        var rbt = BuildTree(keys);
        foreach (int k in keys) bst.Insert(k);

        int[] probe = { 10, 25, 45, 60, 80, 95 };
        Console.WriteLine($"{"Ключ",-8}{"BST: сравнений",-18}{"RBT: сравнений"}");
        foreach (int k in probe)
        {
            bst.Search(k, out int b);
            rbt.Search(k, out int r, out _);
            Console.WriteLine($"{k,-8}{b,-18}{r}");
        }

        // Среднее число сравнений по всем ключам набора.
        double bstAvg = keys.Average(k => { bst.Search(k, out int c); return c; });
        double rbtAvg = keys.Average(k => { rbt.Search(k, out int c, out _); return c; });

        Console.WriteLine();
        Console.WriteLine($"{"Характеристика",-30}{"BST",-12}{"RBT"}");
        Console.WriteLine($"{"Количество узлов",-30}{bst.Count,-12}{rbt.Count}");
        Console.WriteLine($"{"Высота",-30}{bst.GetHeight(),-12}{rbt.GetHeight()}");
        Console.WriteLine($"{"Максимальная глубина",-30}{bst.GetHeight() - 1,-12}{rbt.MaxDepth()}");
        Console.WriteLine($"{"Среднее число сравнений",-30}{bstAvg,-12:F2}{rbtAvg:F2}");
        Console.WriteLine($"Оценка сверху для RBT: 2*log2(n+1) = {2 * Math.Log2(rbt.Count + 1):F2}");
    }

    // Задание 14. Эксперимент с порядком входных данных.
    private static void Task14_Experiments()
    {
        Header("Задание 14. Эксперимент с порядком входных данных");
        int[] ascending = Enumerable.Range(1, 15).ToArray();
        int[] descending = ascending.Reverse().ToArray();
        int[] mixed = { 8, 3, 12, 1, 6, 10, 14, 4, 9, 2, 13, 5, 11, 7, 15 };

        (string name, int[] keys)[] sets = { ("Возрастание", ascending), ("Убывание", descending), ("Смешанный", mixed) };
        Console.WriteLine($"{"Порядок",-15}{"Высота BST",-12}{"Высота RBT"}");
        foreach (var (name, keys) in sets)
        {
            var bst = new BinarySearchTree();
            foreach (int k in keys) bst.Insert(k);
            var rbt = BuildTree(keys);
            Console.WriteLine($"{name,-15}{bst.GetHeight(),-12}{rbt.GetHeight()}");
            if (!rbt.IsValid()) Console.WriteLine($"  ОШИБКА: RBT некорректен для {name}");
        }
        Console.WriteLine("Вывод: обычный BST деградирует до высоты n на упорядоченных данных,");
        Console.WriteLine("красно-чёрное дерево держит высоту O(log n) для любого порядка.");
    }

    // Задание 15. Проверка инвариантов после каждой операции.
    private static void Task15_ValidateAfterOps()
    {
        Header("Задание 15. Проверка инвариантов после каждой операции");
        var tree = new RedBlackTree();
        foreach (int k in new[] { 35, 47, 21, 60, 12, 50 })
        {
            Console.Write($"Insert {k,3}  ");
            tree.Insert(MakeService(k));
            PrintValidation(tree);
        }
        foreach (int k in new[] { 21, 35, 60 })
        {
            Console.Write($"Delete {k,3}  ");
            tree.Remove(k);
            PrintValidation(tree);
        }
    }

    public static void PrintStats(RedBlackTree tree)
    {
        Console.WriteLine($"   Количество сервисов: {tree.Count}");
        Console.WriteLine($"   Высота дерева: {tree.GetHeight()}");
        Console.WriteLine($"   Красных узлов: {tree.CountColor(Color.Red)}");
        Console.WriteLine($"   Чёрных узлов: {tree.CountColor(Color.Black)}");
        Console.WriteLine($"   Листьев: {tree.CountLeaves()}");
        Console.WriteLine($"   Максимальная глубина: {tree.MaxDepth()}");
        Console.WriteLine($"   Средняя глубина: {tree.AverageDepth():F2}");
        foreach (var (type, cnt) in tree.CountByType().OrderBy(kv => kv.Key))
            Console.WriteLine($"   {type}: {cnt}");
    }
}

// Интерактивная консольная программа для учёта программных сервисов (задача 16).

public static class Program
{
    // Без аргументов — демонстрация заданий 1–15, без ожидания ввода.
    // "menu" — интерактивное прикладное меню (задача 16).
    public static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        bool menuMode = args.Any(a => a.Equals("menu", StringComparison.OrdinalIgnoreCase));
        if (menuMode)
        {
            new ServiceApp().Run();
        }
        else
        {
            BinarySearchTreeTask.Run();
            DemoRunner.Run();
        }
        return 0;
    }
}
