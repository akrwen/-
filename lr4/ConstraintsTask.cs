namespace Lab04_DSU;

public enum Relation { Equal, NotEqual }

public struct Constraint
{
    public int A, B;
    public Relation Type;
}

public static class ConstraintsTask
{
    // ---------- Задание 9: ограничения ----------
    private static void Task09_Constraints()
    {
        Header("Задание 9. Проверка системы ограничений");
        Constraint[] constraints =
        {
            new() { A = 0, B = 1, Type = Relation.Equal },
            new() { A = 1, B = 2, Type = Relation.Equal },
            new() { A = 3, B = 4, Type = Relation.Equal },
            new() { A = 0, B = 2, Type = Relation.NotEqual },
            new() { A = 2, B = 3, Type = Relation.NotEqual },
            new() { A = 4, B = 5, Type = Relation.NotEqual },
        };
        Console.WriteLine("Исходный набор ограничений:");
        bool ok1 = CheckConstraints(constraints, 6);
        Console.WriteLine(ok1 ? "  система совместна" : "  система противоречива: найден конфликт");

        constraints[3].B = 5; // заменяем 0 != 2 на 0 != 5
        Console.WriteLine("\nПосле замены ограничения 0 != 2 на 0 != 5:");
        bool ok2 = CheckConstraints(constraints, 6);
        Console.WriteLine(ok2 ? "  система совместна" : "  система противоречива: найден конфликт");
    }

    public static bool CheckConstraints(Constraint[] constraints, int n, bool verbose = true)
    {
        var dsu = new DisjointSet(n, DsuMode.SizeAndCompression);
        foreach (var c in constraints.Where(c => c.Type == Relation.Equal))
            dsu.Union(c.A, c.B); // сначала обрабатываем все равенства
        bool ok = true;
        foreach (var c in constraints.Where(c => c.Type == Relation.NotEqual))
            if (dsu.Connected(c.A, c.B))
            {
                if (verbose) Console.WriteLine($"  КОНФЛИКТ: {c.A} != {c.B}, но представители совпадают");
                ok = false;
            }
        return ok;
    }


    public static void Run()
    {
        Task09_Constraints();
    }

    private static void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }
}
