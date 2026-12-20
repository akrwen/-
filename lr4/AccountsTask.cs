namespace Lab04_DSU;

public enum AccountType { Personal, Work }

public struct Account
{
    public string Name;
    public AccountType Type;
    public string[] Emails;
}

public static class AccountsTask
{
    // ---------- Задание 8: аккаунты ----------
    private static void Task08_Accounts()
    {
        Header("Задание 8. Объединение пользовательских аккаунтов");
        Account[] accounts =
        {
            new() { Name = "Анна",       Type = AccountType.Personal, Emails = new[] { "a@test.example", "b@test.example" } },
            new() { Name = "Анна",       Type = AccountType.Work,     Emails = new[] { "b@test.example", "c@test.example" } },
            new() { Name = "А. Иванова", Type = AccountType.Personal, Emails = new[] { "c@test.example" } },
            new() { Name = "Иван",       Type = AccountType.Work,     Emails = new[] { "d@test.example" } },
            new() { Name = "Иван",       Type = AccountType.Personal, Emails = new[] { "e@test.example" } },
            new() { Name = "Пётр",       Type = AccountType.Work,     Emails = new[] { "d@test.example", "f@test.example" } },
        };
        Console.WriteLine("Исходные 6 записей (объединение только по общему адресу):");
        var dsu = BuildAccountDsu(accounts);
        PrintAccountGroups(accounts, dsu);
        Console.WriteLine($"Транзитивность: Connected(0,2) = {dsu.Connected(0, 2)} (через запись 1 с общим адресом c@)");
        Console.WriteLine($"Одинаковые имена без общей почты: Connected(3,4) = {dsu.Connected(3, 4)} (разные группы)");

        Array.Resize(ref accounts, 8);
        accounts[6] = new() { Name = "Иван", Type = AccountType.Work, Emails = new[] { "d@test.example", "e@test.example" } }; // связывает {3,5} и {4}
        accounts[7] = new() { Name = "Ольга", Type = AccountType.Personal, Emails = new[] { "g@test.example" } };
        Console.WriteLine("\nДополненный массив: запись 6 имеет адреса d@ и e@ и связывает две существующие группы:");
        var dsu2 = BuildAccountDsu(accounts);
        PrintAccountGroups(accounts, dsu2);
    }

    public static DisjointSet BuildAccountDsu(Account[] accounts)
    {
        var dsu = new DisjointSet(accounts.Length, DsuMode.SizeAndCompression);
        for (int i = 0; i < accounts.Length; i++)
            for (int j = i + 1; j < accounts.Length; j++)
                foreach (string e1 in accounts[i].Emails)
                    foreach (string e2 in accounts[j].Emails)
                        if (e1 == e2) dsu.Union(i, j); // точное сравнение строк
        return dsu;
    }

    private static void PrintAccountGroups(Account[] accounts, DisjointSet dsu)
    {
        foreach (var (root, members) in dsu.GetGroups().OrderBy(kv => kv.Key))
        {
            var emails = members.SelectMany(m => accounts[m].Emails).Distinct().OrderBy(e => e);
            Console.WriteLine($"  {{{string.Join(",", members)}}} -> уникальные адреса: {string.Join("; ", emails)}");
        }
    }


    public static void Run()
    {
        Task08_Accounts();
    }

    private static void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }
}
