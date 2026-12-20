namespace lr1;

public static class coins
{
    public static void Run()
    {
        Console.WriteLine("=== Задание 1. Монеты 1, 3, 4, сумма 6 ===");
        int[] coins = { 4, 3, 1 };
        int rest = 6;
        var greedy = new List<int>();

        foreach (int coin in coins)
        {
            while (rest >= coin)
            {
                greedy.Add(coin);
                rest -= coin;
            }
        }

        Console.WriteLine("Жадный алгоритм: " + string.Join(" + ", greedy));
        Console.WriteLine($"Количество монет: {greedy.Count}");
        Console.WriteLine("Оптимум, найденный вручную: 3 + 3 = 6; количество монет: 2.");
    }
}
