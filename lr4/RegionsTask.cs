namespace Lab04_DSU;



public static class RegionsTask
{
   
    private static void Task10_Regions()
    {
        Header("Задание 10. Связные области двумерного массива");
        int[,] map =
        {
            { 1, 1, 0, 0, 1 },
            { 0, 1, 0, 1, 1 },
            { 0, 0, 0, 0, 0 },
            { 1, 0, 1, 1, 0 }
        };
        PrintRegions(map);
        map[1, 2] = 1; 
        map[2, 2] = 1;
        Console.WriteLine("\nПосле активации клеток (1,2) и (2,2):");
        PrintRegions(map);
    }

    private static DisjointSet BuildRegionDsu(int[,] map)
    {
        int rows = map.GetLength(0), columns = map.GetLength(1);
        var dsu = new DisjointSet(rows * columns, DsuMode.SizeAndCompression);
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < columns; j++)
            {
                if (map[i, j] == 0) continue;
                int id = i * columns + j;
                if (j + 1 < columns && map[i, j + 1] == 1) dsu.Union(id, id + 1);     // сосед справа
                if (i + 1 < rows && map[i + 1, j] == 1) dsu.Union(id, id + columns); // сосед снизу
            }
        return dsu;
    }

    public static int CountRegions(int[,] map)
    {
        var dsu = BuildRegionDsu(map);
        int rows = map.GetLength(0), columns = map.GetLength(1);
        var roots = new HashSet<int>();
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < columns; j++)
                if (map[i, j] == 1) roots.Add(dsu.Find(i * columns + j));
        return roots.Count;
    }

    private static void PrintRegions(int[,] map)
    {
        int rows = map.GetLength(0), columns = map.GetLength(1);
        var dsu = BuildRegionDsu(map);
        var roots = new SortedSet<int>(); 
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < columns; j++)
                if (map[i, j] == 1) roots.Add(dsu.Find(i * columns + j));
        Console.WriteLine($"Число областей: {roots.Count}");

        var label = new Dictionary<int, int>();
        int next = 1;
        foreach (int r in roots) label[r] = next++;

        foreach (var (root, members) in dsu.GetGroups().OrderBy(kv => label.GetValueOrDefault(kv.Key, int.MaxValue)))
        {
            if (!label.ContainsKey(root)) continue; // множества неактивных клеток не считаем
            int sz = members.Count(m => map[m / columns, m % columns] == 1);
            string cells = string.Join(", ", members.Select(m => $"({m / columns},{m % columns})"));
            Console.WriteLine($"  Область {label[root]}: размер {sz}, клетки: {cells}");
        }

        Console.WriteLine("Карта с номерами областей (. — пусто):");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
                Console.Write(map[i, j] == 0 ? "  . " : $" {label[dsu.Find(i * columns + j)]}  ");
            Console.WriteLine();
        }
    }

    private static void Task11_DynamicActivation()
    {
        Header("Задание 11. Динамическая активация клеток (3 x 4)");
        int rows = 3, columns = 4;
        int[,] active = new int[rows, columns];
        var dsu = new DisjointSet(rows * columns, DsuMode.SizeAndCompression);
        int regions = 0;
        (int, int)[] moves = { (0, 0), (0, 2), (0, 1), (2, 3), (1, 3), (0, 3), (0, 3) };
        (int, int)[] dirs = { (0, 1), (0, -1), (1, 0), (-1, 0) };
        Console.WriteLine("Шаг\tКлетка\tЧисло областей");
        int step = 0;
        foreach (var (r, c) in moves)
        {
            step++;
            if (active[r, c] == 1)
            {
                Console.WriteLine($"{step}\t({r},{c})\t{regions}  (повторная активация — без изменений)");
                continue;
            }
            active[r, c] = 1;
            regions++; 
            int id = r * columns + c;
            foreach (var (dr, dc) in dirs)
            {
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= columns) continue; 
                if (active[nr, nc] == 0) continue;
                if (dsu.Union(id, nr * columns + nc)) regions--; 
            }
            Console.WriteLine($"{step}\t({r},{c})\t{regions}");
        }
        Console.WriteLine("Ожидаемая контрольная последовательность: 1, 2, 1, 2, 2, 1, 1");
    }



    public static (int RegionsAfter, bool Unchanged) RepeatActivation()
    {
        int rows = 3, columns = 4;
        int[,] active = new int[rows, columns];
        var dsu = new DisjointSet(rows * columns, DsuMode.SizeAndCompression);
        int regions = 0;
        (int, int)[] dirs = { (0, 1), (0, -1), (1, 0), (-1, 0) };
        void Activate(int r, int c)
        {
            if (active[r, c] == 1) return; 
            active[r, c] = 1;
            regions++;
            int id = r * columns + c;
            foreach (var (dr, dc) in dirs)
            {
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= columns) continue;
                if (active[nr, nc] == 0) continue;
                if (dsu.Union(id, nr * columns + nc)) regions--;
            }
        }
        Activate(0, 0);
        Activate(0, 1);
        int afterFirst = regions;
        Activate(0, 1); // повтор
        return (regions, regions == afterFirst);
    }


    public static void Run()
    {
        Task10_Regions();
        Task11_DynamicActivation();
    }

    private static void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }
}
