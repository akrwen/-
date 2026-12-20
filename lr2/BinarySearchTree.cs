namespace Lab02_RedBlackTree;

public class BstNode
{
    public int Key;
    public BstNode? Left;
    public BstNode? Right;

    public BstNode(int key) => Key = key;
}

// Обычное двоичное дерево поиска (без балансировки) — для сравнения с RBT.

public class BinarySearchTree
{
    private BstNode? root;

    public int Count { get; private set; }

    public void Insert(int key)
    {
        BstNode newNode = new(key);
        if (root == null)
        {
            root = newNode;
            Count++;
            return;
        }
        BstNode current = root;
        while (true)
        {
            if (key < current.Key)
            {
                if (current.Left == null) { current.Left = newNode; Count++; return; }
                current = current.Left;
            }
            else if (key > current.Key)
            {
                if (current.Right == null) { current.Right = newNode; Count++; return; }
                current = current.Right;
            }
            else return; // дубликаты не добавляем
        }
    }

    // Поиск с подсчётом сравнений. Возвращает true, если ключ найден.
    public bool Search(int key, out int comparisons)
    {
        comparisons = 0;
        BstNode? current = root;
        while (current != null)
        {
            comparisons++;
            if (key == current.Key) return true;
            current = key < current.Key ? current.Left : current.Right;
        }
        return false;
    }

    private static int Height(BstNode? node) =>
        node == null ? 0 : 1 + Math.Max(Height(node.Left), Height(node.Right));

    public int GetHeight() => Height(root);

    public string InOrderString()
    {
        var parts = new List<string>();
        InOrder(root, parts);
        return string.Join(" ", parts);
    }

    private static void InOrder(BstNode? node, List<string> parts)
    {
        if (node == null) return;
        InOrder(node.Left, parts);
        parts.Add(node.Key.ToString());
        InOrder(node.Right, parts);
    }
}

// Красно-чёрное дерево: самобалансирующееся BST.
// Инварианты: корень чёрный; красный узел не имеет красных потомков;
// все пути от узла до NIL содержат одинаковое число чёрных узлов.

public static class BinarySearchTreeTask
{
    public static void Run()
    {
        Console.WriteLine("=== Задание 1. Обычный двоичный дерево поиска ===");
        int[] sequential = { 10, 20, 30, 40, 50, 60, 70, 80, 90 };
        int[] balanced = { 50, 20, 70, 10, 30, 60, 80, 40, 90 };
        var first = new BinarySearchTree();
        var second = new BinarySearchTree();
        foreach (int key in sequential) first.Insert(key);
        foreach (int key in balanced) second.Insert(key);
        first.Search(10, out int firstMin);
        first.Search(90, out int firstMax);
        second.Search(10, out int secondMin);
        second.Search(90, out int secondMax);
        Console.WriteLine($"Последовательная вставка: высота {first.GetHeight()}, узлов {first.Count}");
        Console.WriteLine($"Изменённый порядок: высота {second.GetHeight()}, узлов {second.Count}");
        Console.WriteLine($"Поиск минимума: {firstMin} против {secondMin} сравнений");
        Console.WriteLine($"Поиск максимума: {firstMax} против {secondMax} сравнений");
    }
}

