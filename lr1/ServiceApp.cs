namespace Lab02_RedBlackTree;

public static class ServiceData
{
    public static Service[] services => new Service[]
    {
        new() { Id = 50, Name = "Payment API",      Type = ServiceType.Api,      Priority = 5, ActiveUsers = 520 },
        new() { Id = 30, Name = "Auth",             Type = ServiceType.Api,      Priority = 5, ActiveUsers = 380 },
        new() { Id = 70, Name = "Gateway",          Type = ServiceType.Api,      Priority = 4, ActiveUsers = 420 },
        new() { Id = 20, Name = "Database",         Type = ServiceType.Database, Priority = 5, ActiveUsers = 600 },
        new() { Id = 10, Name = "Logging",          Type = ServiceType.System,   Priority = 2, ActiveUsers = 80  },
        new() { Id = 25, Name = "User API",         Type = ServiceType.Api,      Priority = 4, ActiveUsers = 810 },
        new() { Id = 15, Name = "Audit Log",        Type = ServiceType.System,   Priority = 3, ActiveUsers = 60  },
        new() { Id = 12, Name = "Cache",            Type = ServiceType.Database, Priority = 4, ActiveUsers = 950 },
        new() { Id = 13, Name = "Message Broker",   Type = ServiceType.System,   Priority = 5, ActiveUsers = 340 },
        new() { Id = 14, Name = "Notification",     Type = ServiceType.System,   Priority = 2, ActiveUsers = 190 },
        new() { Id = 80, Name = "Search Service",   Type = ServiceType.Web,      Priority = 3, ActiveUsers = 730 },
        new() { Id = 90, Name = "Backup",           Type = ServiceType.System,   Priority = 4, ActiveUsers = 45  },
        new() { Id = 60, Name = "Analytics",        Type = ServiceType.Web,      Priority = 3, ActiveUsers = 210 },
        new() { Id = 85, Name = "Media Storage",    Type = ServiceType.Database, Priority = 3, ActiveUsers = 460 },
        new() { Id = 95, Name = "Report Generator", Type = ServiceType.Web,      Priority = 2, ActiveUsers = 120 },
        new() { Id = 5,  Name = "Frontend",         Type = ServiceType.Web,      Priority = 3, ActiveUsers = 250 },
        new() { Id = 35, Name = "CRM Backend",      Type = ServiceType.Web,      Priority = 4, ActiveUsers = 290 },
        new() { Id = 45, Name = "Order API",        Type = ServiceType.Api,      Priority = 5, ActiveUsers = 670 },
    };
}

// Неинтерактивный демонстрационный режим: выполняет задания 1–15 и печатает результаты.

public class ServiceApp
{
    private readonly RedBlackTree tree = new();

    public void Run()
    {
        foreach (var s in ServiceData.services) tree.Insert(s);
        Console.WriteLine($"Загружено начальных сервисов: {tree.Count}");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Добавить сервис");
            Console.WriteLine("2. Найти сервис");
            Console.WriteLine("3. Удалить сервис");
            Console.WriteLine("4. Изменить данные сервиса");
            Console.WriteLine("5. Вывести все сервисы");
            Console.WriteLine("6. Вывести структуру дерева");
            Console.WriteLine("7. Показать статистику");
            Console.WriteLine("8. Проверить корректность дерева");
            Console.WriteLine("9. Завершить работу");
            Console.Write("Команда: ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int command))
            {
                Console.WriteLine("Введите номер пункта меню.");
                continue;
            }
            if (command == 9 || command == 0) break;
            switch (command)
            {
                case 1: AddService(); break;
                case 2: FindService(); break;
                case 3: DeleteService(); break;
                case 4: UpdateService(); break;
                case 5: PrintAll(); break;
                case 6: tree.PrintTree(); break;
                case 7: DemoRunner.PrintStats(tree); break;
                case 8: CheckTree(); break;
                default: Console.WriteLine("Неизвестная команда."); break;
            }
        }
        Console.WriteLine("Работа завершена.");
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? line = Console.ReadLine();
            if (int.TryParse(line, out int value)) return value;
            Console.WriteLine("Введите целое число.");
        }
    }

    private static ServiceType ReadType()
    {
        var types = Enum.GetValues<ServiceType>();
        for (int i = 0; i < types.Length; i++)
            Console.WriteLine($"  {i + 1}. {types[i]}");
        int choice = ReadInt("Тип сервиса (номер): ");
        if (choice >= 1 && choice <= types.Length) return types[choice - 1];
        Console.WriteLine("Некорректный тип, выбран System.");
        return ServiceType.System;
    }

    private void AddService()
    {
        Console.WriteLine("Введите данные нового сервиса:");
        int id = ReadInt("ID: ");
        if (tree.SearchNode(id) != null)
        {
            Console.WriteLine($"Ошибка: сервис с ID {id} уже существует.");
            return;
        }
        Console.Write("Название: ");
        string name = Console.ReadLine() ?? "";
        ServiceType type = ReadType();
        int priority = ReadInt("Приоритет: ");
        int users = ReadInt("Активных пользователей: ");
        var service = new Service { Id = id, Name = name, Type = type, Priority = priority, ActiveUsers = users };
        bool added = tree.Insert(service);
        Console.WriteLine(added ? "Сервис успешно добавлен. Балансировка выполнена." : "Ошибка добавления.");
        Console.WriteLine("RBT validation: " + (tree.IsValid() ? "OK" : "ERROR"));
    }

    private void FindService()
    {
        int id = ReadInt("Введите ID для поиска: ");
        Node? found = tree.Search(id, out int comparisons, out string path);
        Console.WriteLine("Путь поиска: " + path);
        if (found == null)
        {
            Console.WriteLine($"Сервис с ID {id} не найден. Сравнений: {comparisons}.");
            return;
        }
        Service s = found.Data;
        Console.WriteLine($"ID: {s.Id}");
        Console.WriteLine($"Название: {s.Name}");
        Console.WriteLine($"Тип: {s.Type}");
        Console.WriteLine($"Приоритет: {s.Priority}");
        Console.WriteLine($"Активных пользователей: {s.ActiveUsers}");
        Console.WriteLine($"Количество сравнений: {comparisons}");
        Console.WriteLine($"Глубина: {tree.DepthOf(found)}");
        Console.WriteLine($"Цвет узла: {found.Color}");
    }

    private void DeleteService()
    {
        int id = ReadInt("Введите ID для удаления: ");
        if (tree.Remove(id))
        {
            Console.WriteLine($"Удалён сервис с ID {id}.");
            Console.WriteLine("Выполнено восстановление структуры.");
            Console.WriteLine("RBT validation: " + (tree.IsValid() ? "OK" : "ERROR"));
        }
        else Console.WriteLine($"Сервис с ID {id} не найден.");
    }

    private void UpdateService()
    {
        int id = ReadInt("Введите ID сервиса: ");
        Node? node = tree.SearchNode(id);
        if (node == null)
        {
            Console.WriteLine($"Сервис с ID {id} не найден.");
            return;
        }
        Service s = node.Data;
        Console.WriteLine($"Текущие данные: {s}");
        Console.WriteLine("Ключ (ID) изменять нельзя — он определяет положение узла в дереве.");
        Console.WriteLine("Чтобы сменить ID, удалите запись и добавьте её заново.");
        Console.Write("Новое название (Enter — без изменений): ");
        string? name = Console.ReadLine();
        if (!string.IsNullOrEmpty(name)) s.Name = name;
        Console.Write("Новый тип (номер, Enter — без изменений): ");
        string? typeLine = Console.ReadLine();
        var types = Enum.GetValues<ServiceType>();
        if (int.TryParse(typeLine, out int typeChoice) && typeChoice >= 1 && typeChoice <= types.Length)
            s.Type = types[typeChoice - 1];
        Console.Write("Новый приоритет (Enter — без изменений): ");
        string? prioLine = Console.ReadLine();
        if (int.TryParse(prioLine, out int prio)) s.Priority = prio;
        Console.Write("Новое число пользователей (Enter — без изменений): ");
        string? usersLine = Console.ReadLine();
        if (int.TryParse(usersLine, out int users)) s.ActiveUsers = users;
        node.Data = s; // struct: присваиваем изменённое значение обратно в узел
        Console.WriteLine("Данные обновлены: " + node.Data);
    }

    private void PrintAll()
    {
        if (tree.Count == 0) { Console.WriteLine("Дерево пусто."); return; }
        Console.WriteLine($"{"ID",-5}{"Название",-24}{"Тип",-10}{"Приоритет",-10}{"Пользователи"}");
        // In-order обход даёт ordering по ключу — отдельная сортировка не нужна.
        foreach (Node node in tree.InOrderNodes())
        {
            Service s = node.Data;
            Console.WriteLine($"{s.Id,-5}{s.Name,-24}{s.Type,-10}{s.Priority,-10}{s.ActiveUsers}");
        }
    }

    private void CheckTree()
    {
        Console.WriteLine("Проверка структуры...");
        var errors = tree.Validate();
        if (errors.Count == 0)
        {
            Console.WriteLine("BST property: OK");
            Console.WriteLine("Root color: OK");
            Console.WriteLine("Red-red violation: not found");
            Console.WriteLine("Black height: OK");
            Console.WriteLine("Красно-чёрное дерево корректно.");
        }
        else
        {
            foreach (var e in errors) Console.WriteLine("Нарушение: " + e);
            Console.WriteLine("Дерево некорректно!");
        }
    }
}

