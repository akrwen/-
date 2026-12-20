namespace lr1;

public struct NumPair
{
    public int X;
    public int Y;

    public NumPair(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public static class SortTask
{
    private static NumPair[] Items() => new[]
    {
        new NumPair(5, 12), new NumPair(3, 7), new NumPair(8, 9), new NumPair(1, 15),
        new NumPair(6, 6), new NumPair(2, 10), new NumPair(9, 4), new NumPair(4, 13),
        new NumPair(7, 8), new NumPair(10, 2)
    };

    public static void Run()
    {
        Console.WriteLine("\n=== Задание 2. Сортировка числовых объектов ===");
        NumPair[] source = Items();
        Console.WriteLine("Исходный порядок:");
        Print(source);
        PrintSorted("x → min", source, (a, b) => a.X.CompareTo(b.X));
        PrintSorted("y → min", source, (a, b) => a.Y.CompareTo(b.Y));
        PrintSorted("(y − x) → min", source, (a, b) => (a.Y - a.X).CompareTo(b.Y - b.X));
    }

    private static void PrintSorted(string title, NumPair[] source, Comparison<NumPair> comparison)
    {
        var items = (NumPair[])source.Clone();
        Array.Sort(items, comparison);
        Console.WriteLine($"\n{title}:");
        Print(items);
    }

    private static void Print(NumPair[] items) =>
        Console.WriteLine(string.Join(" -> ", items.Select(p => $"({p.X};{p.Y})")));
}
