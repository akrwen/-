namespace Lab04_DSU;

public enum DeviceType { Computer, Server, Switch, Router }

public enum LinkStatus { Active, Planned, Disabled }

public struct Device
{
    public int Id;
    public string Name;
    public DeviceType Type;
}

public struct NetworkLink
{
    public int From, To, Cost;
    public LinkStatus Status;
}


public static class NetworkLab
{
    public static readonly Device[] devices =
    {
        new() { Id = 0, Name = "PC-01",     Type = DeviceType.Computer },
        new() { Id = 1, Name = "PC-02",     Type = DeviceType.Computer },
        new() { Id = 2, Name = "Switch-01", Type = DeviceType.Switch },
        new() { Id = 3, Name = "Server-01", Type = DeviceType.Server },
        new() { Id = 4, Name = "Switch-02", Type = DeviceType.Switch },
        new() { Id = 5, Name = "Server-02", Type = DeviceType.Server },
        new() { Id = 6, Name = "Router-01", Type = DeviceType.Router },
        new() { Id = 7, Name = "PC-03",     Type = DeviceType.Computer },
    };

    public static readonly NetworkLink[] links =
    {
        new() { From = 0, To = 1, Cost = 4, Status = LinkStatus.Active },
        new() { From = 0, To = 2, Cost = 3, Status = LinkStatus.Planned },
        new() { From = 1, To = 2, Cost = 2, Status = LinkStatus.Active },
        new() { From = 1, To = 3, Cost = 5, Status = LinkStatus.Planned },
        new() { From = 2, To = 3, Cost = 6, Status = LinkStatus.Planned },
        new() { From = 3, To = 4, Cost = 4, Status = LinkStatus.Active },
        new() { From = 4, To = 5, Cost = 2, Status = LinkStatus.Active },
        new() { From = 3, To = 5, Cost = 7, Status = LinkStatus.Active },
        new() { From = 5, To = 6, Cost = 3, Status = LinkStatus.Planned },
        new() { From = 4, To = 6, Cost = 5, Status = LinkStatus.Planned },
        new() { From = 6, To = 7, Cost = 4, Status = LinkStatus.Active },
        new() { From = 5, To = 7, Cost = 6, Status = LinkStatus.Planned },
    };

    public static DisjointSet BuildDsu(NetworkLink[] links)
    {
        var dsu = new DisjointSet(devices.Length, DsuMode.SizeAndCompression);
        foreach (var e in links)
            if (e.Status == LinkStatus.Active)
                dsu.Union(e.From, e.To);
        return dsu;
    }

    public static void PrintGroups(DisjointSet dsu)
    {
        foreach (var (root, members) in dsu.GetGroups().OrderBy(kv => kv.Key))
        {
            string names = string.Join(", ", members.Select(m => $"{m}({devices[m].Name})"));
            Console.WriteLine($"  корень {root}: {{{names}}} (размер {members.Count})");
        }
        Console.WriteLine($"  Число компонент: {dsu.components}");
    }

    public static void RunTask12()
    {
        Console.WriteLine("=== Задание 12. Анализ связности компьютерной сети ===");
        var links = (NetworkLink[])NetworkLab.links.Clone(); // работаем с копией, исходный набор не меняем

        Console.WriteLine("Обработка активных рёбер по порядку:");
        var dsu = new DisjointSet(devices.Length, DsuMode.SizeAndCompression);
        foreach (var e in links.Where(e => e.Status == LinkStatus.Active))
        {
            bool merged = dsu.Union(e.From, e.To);
            Console.WriteLine($"  Union({e.From},{e.To}) = {merged}" +
                (merged ? "" : "  <- ребро образует цикл"));
        }
        Console.WriteLine("Группы устройств:");
        PrintGroups(dsu);

        (int, int)[] pairs = { (0, 2), (0, 3), (3, 5), (6, 7), (2, 6) };
        foreach (var (a, b) in pairs)
            Console.WriteLine($"  Connected({a},{b}) = {dsu.Connected(a, b)}");


        SetStatus(links, 2, 3, LinkStatus.Active);
        SetStatus(links, 5, 6, LinkStatus.Active);
        var dsuAll = BuildDsu(links);
        Console.WriteLine("\nПосле активации рёбер 2-3 и 5-6:");
        PrintGroups(dsuAll);


        SetStatus(links, 2, 3, LinkStatus.Disabled);
        var dsuSplit = BuildDsu(links);
        Console.WriteLine("\nПосле отключения ребра 2-3 и перестроения DSU:");
        PrintGroups(dsuSplit);
        Console.WriteLine($"Для объединения k={dsuSplit.components} компонент нужно минимум k-1 = {dsuSplit.components - 1} дополнительных соединений.");
    }

    private static bool SameEdge(NetworkLink link, int from, int to) =>
        (link.From == from && link.To == to) || (link.From == to && link.To == from);

    public static bool HasDuplicateLinks(NetworkLink[] links)
    {
        for (int i = 0; i < links.Length; i++)
            for (int j = i + 1; j < links.Length; j++)
                if (SameEdge(links[i], links[j].From, links[j].To))
                    return true;
        return false;
    }

    public static bool SetStatus(NetworkLink[] links, int from, int to, LinkStatus status)
    {
        int found = -1;
        for (int i = 0; i < links.Length; i++)
        {
            if (!SameEdge(links[i], from, to)) continue;
            if (found >= 0) return false;
            found = i;
        }
        if (found < 0) return false;
        links[found].Status = status;
        return true;
    }

    public static (int Edges, long Total) Kruskal(NetworkLink[] links, string title, bool printEdges = true)
    {
        if (printEdges) Console.WriteLine($"--- {title} ---");
        var sorted = Array.FindAll(links, e => e.Status != LinkStatus.Disabled);
        Array.Sort(sorted, (a, b) => a.Cost.CompareTo(b.Cost));
        var mst = new DisjointSet(devices.Length, DsuMode.SizeAndCompression);
        int count = 0;
        long total = 0;
        foreach (var e in sorted)
        {
            if (mst.Union(e.From, e.To))
            {
                count++;
                total += e.Cost;
                if (printEdges) Console.WriteLine($"  ребро {e.From}-{e.To}: вес {e.Cost}");
            }
            if (count == devices.Length - 1) break;
        }
        if (printEdges)
        {
            if (count == devices.Length - 1)
                Console.WriteLine($"  Рёбер в остове: {count}, суммарный вес: {total}");
            else
                Console.WriteLine($"  Единого остова нет: построен минимальный остовный ЛЕС из {count} рёбер (нужно {devices.Length - 1}), вес {total}");
        }
        return (count, total);
    }

    public static void RunTask13()
    {
        Console.WriteLine();
        Console.WriteLine("=== Задание 13. Алгоритм Краскала ===");
        var links = (NetworkLink[])NetworkLab.links.Clone();
        Kruskal(links, "Исходный набор (активные + планируемые рёбра)");

        links[7].Cost = 1; // 3-5: 7 -> 1
        links[0].Cost = 8; // 0-1: 4 -> 8
        Kruskal(links, "После изменения весов: 3-5 = 1, 0-1 = 8");

        var isolated = (NetworkLink[])NetworkLab.links.Clone();
        for (int i = 0; i < isolated.Length; i++)
            if (isolated[i].From == 7 || isolated[i].To == 7)
                isolated[i].Status = LinkStatus.Disabled;
        Kruskal(isolated, "После отключения всех рёбер устройства 7 (PC-03)");
    }


    public static void RunMenu()
    {
        var links = (NetworkLink[])NetworkLab.links.Clone();
        while (true)
        {
            Console.WriteLine("\nМеню сети: 1 — проверить связность пары, 2 — вывести группы,");
            Console.WriteLine("3 — активировать ребро, 4 — отключить ребро, 0 — выход");
            Console.Write("> ");
            string? input = Console.ReadLine()?.Trim();
            switch (input)
            {
                case "1":
                    Console.Write("Устройства (a b): ");
                    var parts = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length == 2 && int.TryParse(parts[0], out int a) && int.TryParse(parts[1], out int b)
                        && a >= 0 && a < devices.Length && b >= 0 && b < devices.Length)
                        Console.WriteLine($"Connected({a},{b}) = {BuildDsu(links).Connected(a, b)}");
                    else
                        Console.WriteLine("Некорректные идентификаторы устройств.");
                    break;
                case "2":
                    PrintGroups(BuildDsu(links));
                    break;
                case "3":
                case "4":
                    Console.Write("Ребро (from to): ");
                    var ep = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (ep.Length != 2 || !int.TryParse(ep[0], out int f) || !int.TryParse(ep[1], out int t)
                        || f < 0 || f >= devices.Length || t < 0 || t >= devices.Length || f == t)
                    {
                        Console.WriteLine("Некорректные идентификаторы устройств.");
                        break;
                    }
                    if (HasDuplicateLinks(links))
                    {
                        Console.WriteLine("В списке соединений есть дублирующие рёбра. Сначала удалите дубли.");
                        break;
                    }
                    var wanted = input == "3" ? LinkStatus.Active : LinkStatus.Disabled;
                    if (!SetStatus(links, f, t, wanted))
                        Console.WriteLine("Такого ребра нет в списке соединений.");
                    else
                        Console.WriteLine($"Ребро {f}-{t} переведено в статус {wanted}. DSU перестроен заново.");
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }
}
