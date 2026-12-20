namespace Lab02_RedBlackTree;

using System.Text;

public enum Color
{
    Red,
    Black
}

// Категориальное поле объекта предметной области.

public enum ServiceType
{
    Web,
    Database,
    Api,
    System
}

// Пользовательские данные: Id используется как ключ дерева.

public struct Service
{
    public int Id;
    public string Name;
    public ServiceType Type;
    public int Priority;
    public int ActiveUsers;

    public override string ToString() =>
        $"{Id,-4} {Name,-24} {Type,-9}prio:{Priority} users:{ActiveUsers}";
}

// Узел дерева — класс (ссылочный тип): Left/Right/Parent связывают узлы между собой.

public class Node
{
    public Service Data;
    public Color Color;
    public Node? Left;
    public Node? Right;
    public Node? Parent;

    public Node(Service data)
    {
        Data = data;
        Color = Color.Red; // новый узел всегда красный
    }

    public char ColorChar => Color == Color.Red ? 'R' : 'B';
}

public class RedBlackTree
{
    private Node? root;
    private bool traceEnabled;

    // Счётчики случаев балансировки (для отчёта и демонстрации).
    public int CasesLL, CasesRR, CasesLR, CasesRL, CasesRecolor;

    public int Count { get; private set; }

    public void SetTrace(bool enabled) => traceEnabled = enabled;

    private void Trace(string message)
    {
        if (traceEnabled) Console.WriteLine(message);
    }

    private static Color ColorOf(Node? node) => node?.Color ?? Color.Black; // NIL — чёрный

    public Node? Root => root;

    // ---------- Вставка ----------

    public bool Insert(Service value)
    {
        Node newNode = new(value);
        Node? parent = null;
        Node? current = root;
        while (current != null)
        {
            parent = current;
            if (value.Id < current.Data.Id) current = current.Left;
            else if (value.Id > current.Data.Id) current = current.Right;
            else return false; // такой ключ уже существует
        }
        newNode.Parent = parent;
        if (parent == null) root = newNode;
        else if (value.Id < parent.Data.Id) parent.Left = newNode;
        else parent.Right = newNode;
        Count++;
        Trace($"Вставка ключа: {value.Id}");
        FixInsert(newNode);
        return true;
    }

    private void FixInsert(Node node)
    {
        while (node.Parent != null && node.Parent.Color == Color.Red)
        {
            Node parent = node.Parent;
            Node grandParent = parent.Parent!; // красный родитель != корня => дедушка есть
            if (parent == grandParent.Left)
            {
                Node? uncle = grandParent.Right;
                if (ColorOf(uncle) == Color.Red)
                {
                    CasesRecolor++;
                    Trace($"Дядя {uncle!.Data.Id} красный -> перекрашивание: родитель {parent.Data.Id}(B), дядя {uncle.Data.Id}(B), дедушка {grandParent.Data.Id}(R)");
                    parent.Color = Color.Black;
                    uncle.Color = Color.Black;
                    grandParent.Color = Color.Red;
                    node = grandParent;
                }
                else
                {
                    if (node == parent.Right)
                    {
                        CasesLR++;
                        Trace($"Случай LR: узел {node.Data.Id} — правый потомок левого потомка. Левый поворот вокруг {parent.Data.Id}");
                        node = parent;
                        LeftRotate(node);
                        parent = node.Parent!;
                        grandParent = parent.Parent!;
                    }
                    else
                    {
                        CasesLL++;
                        Trace($"Случай LL: узел {node.Data.Id} — левый потомок левого потомка. Правый поворот вокруг {grandParent.Data.Id}");
                    }
                    Trace($"Перекраска: родитель {parent.Data.Id}(B), дедушка {grandParent.Data.Id}(R); правый поворот вокруг {grandParent.Data.Id}");
                    parent.Color = Color.Black;
                    grandParent.Color = Color.Red;
                    RightRotate(grandParent);
                }
            }
            else
            {
                Node? uncle = grandParent.Left;
                if (ColorOf(uncle) == Color.Red)
                {
                    CasesRecolor++;
                    Trace($"Дядя {uncle!.Data.Id} красный -> перекрашивание: родитель {parent.Data.Id}(B), дядя {uncle.Data.Id}(B), дедушка {grandParent.Data.Id}(R)");
                    parent.Color = Color.Black;
                    uncle.Color = Color.Black;
                    grandParent.Color = Color.Red;
                    node = grandParent;
                }
                else
                {
                    if (node == parent.Left)
                    {
                        CasesRL++;
                        Trace($"Случай RL: узел {node.Data.Id} — левый потомок правого потомка. Правый поворот вокруг {parent.Data.Id}");
                        node = parent;
                        RightRotate(node);
                        parent = node.Parent!;
                        grandParent = parent.Parent!;
                    }
                    else
                    {
                        CasesRR++;
                        Trace($"Случай RR: узел {node.Data.Id} — правый потомок правого потомка. Левый поворот вокруг {grandParent.Data.Id}");
                    }
                    Trace($"Перекраска: родитель {parent.Data.Id}(B), дедушка {grandParent.Data.Id}(R); левый поворот вокруг {grandParent.Data.Id}");
                    parent.Color = Color.Black;
                    grandParent.Color = Color.Red;
                    LeftRotate(grandParent);
                }
            }
        }
        if (root != null) root.Color = Color.Black;
    }

    // ---------- Повороты ----------

    // Левый поворот вокруг x: правый потомок y занимает место x.
    private void LeftRotate(Node x)
    {
        Node? y = x.Right;
        if (y == null) return;
        x.Right = y.Left;
        if (y.Left != null) y.Left.Parent = x;
        y.Parent = x.Parent;
        if (x.Parent == null) root = y;
        else if (x == x.Parent.Left) x.Parent.Left = y;
        else x.Parent.Right = y;
        y.Left = x;
        x.Parent = y;
    }

    // Правый поворот вокруг y: левый потомок x занимает место y.
    private void RightRotate(Node y)
    {
        Node? x = y.Left;
        if (x == null) return;
        y.Left = x.Right;
        if (x.Right != null) x.Right.Parent = y;
        x.Parent = y.Parent;
        if (y.Parent == null) root = x;
        else if (y == y.Parent.Right) y.Parent.Right = x;
        else y.Parent.Left = x;
        x.Right = y;
        y.Parent = x;
    }

    // ---------- Поиск ----------

    public Node? SearchNode(int key)
    {
        Node? current = root;
        while (current != null)
        {
            if (key == current.Data.Id) return current;
            current = key < current.Data.Id ? current.Left : current.Right;
        }
        return null;
    }

    // Поиск с путём и числом сравнений.
    public Node? Search(int key, out int comparisons, out string path)
    {
        comparisons = 0;
        var sb = new StringBuilder();
        Node? current = root;
        while (current != null)
        {
            comparisons++;
            sb.Append(current.Data.Id);
            if (key == current.Data.Id)
            {
                path = sb.ToString();
                return current;
            }
            sb.Append(" -> ");
            current = key < current.Data.Id ? current.Left : current.Right;
        }
        sb.Append("NIL");
        path = sb.ToString();
        return null;
    }

    public int DepthOf(Node node)
    {
        int depth = 0;
        Node? current = node;
        while (current.Parent != null)
        {
            depth++;
            current = current.Parent;
        }
        return depth;
    }

    // ---------- Обходы ----------

    public List<Node> InOrderNodes()
    {
        var result = new List<Node>();
        InOrder(root, result);
        return result;
    }

    private static void InOrder(Node? node, List<Node> result)
    {
        if (node == null) return;
        InOrder(node.Left, result);
        result.Add(node);
        InOrder(node.Right, result);
    }

    public string InOrderString() => TraversalString(InOrderNodes());

    public string PreOrderString()
    {
        var result = new List<Node>();
        PreOrder(root, result);
        return TraversalString(result);
    }

    private static void PreOrder(Node? node, List<Node> result)
    {
        if (node == null) return;
        result.Add(node);
        PreOrder(node.Left, result);
        PreOrder(node.Right, result);
    }

    public string PostOrderString()
    {
        var result = new List<Node>();
        PostOrder(root, result);
        return TraversalString(result);
    }

    private static void PostOrder(Node? node, List<Node> result)
    {
        if (node == null) return;
        PostOrder(node.Left, result);
        PostOrder(node.Right, result);
        result.Add(node);
    }

    private static string TraversalString(List<Node> nodes) =>
        string.Join(" ", nodes.Select(n => $"{n.Data.Id}({n.ColorChar})"));

    // ---------- Вывод дерева (повёрнутый вид) ----------

    public void PrintTree()
    {
        if (root == null) { Console.WriteLine("(дерево пусто)"); return; }
        PrintTreeHelper(root, "");
    }

    private static void PrintTreeHelper(Node? node, string indent)
    {
        if (node == null) return;
        PrintTreeHelper(node.Right, indent + "        ");
        Console.WriteLine(indent + $"{node.Data.Id}({node.ColorChar})");
        PrintTreeHelper(node.Left, indent + "        ");
    }

    // ---------- Удаление ----------

    private static Node Minimum(Node node)
    {
        Node current = node;
        while (current.Left != null) current = current.Left;
        return current;
    }

    // Пересадка: поддерево u заменяется поддеревом v.
    private void Transplant(Node u, Node? v)
    {
        if (u.Parent == null) root = v;
        else if (u == u.Parent.Left) u.Parent.Left = v;
        else u.Parent.Right = v;
        if (v != null) v.Parent = u.Parent;
    }

    public bool Remove(int key)
    {
        Node? z = SearchNode(key);
        if (z == null) return false;
        Trace($"Удаление ключа: {key}");
        Node y = z;
        Color yOriginalColor = y.Color;
        Node? x;
        Node? xParent;
        if (z.Left == null)
        {
            x = z.Right; xParent = z.Parent;
            Trace($"Узел {key} без левого потомка -> трансплантация правого поддерева");
            Transplant(z, z.Right);
        }
        else if (z.Right == null)
        {
            x = z.Left; xParent = z.Parent;
            Trace($"Узел {key} без правого потомка -> трансплантация левого поддерева");
            Transplant(z, z.Left);
        }
        else
        {
            y = Minimum(z.Right);
            yOriginalColor = y.Color;
            x = y.Right;
            if (y.Parent == z)
            {
                xParent = y;
                if (x != null) x.Parent = y;
            }
            else
            {
                xParent = y.Parent;
                Trace($"Узел {key} с двумя потомками: минимум правого поддерева {y.Data.Id} заменяет его");
                Transplant(y, y.Right);
                y.Right = z.Right;
                y.Right.Parent = y;
            }
            Transplant(z, y);
            y.Left = z.Left;
            y.Left.Parent = y;
            y.Color = z.Color;
        }
        Count--;
        if (yOriginalColor == Color.Black)
        {
            Trace("Удалён чёрный узел -> восстановление чёрной высоты (FixDelete)");
            FixDelete(x, xParent);
        }
        return true;
    }

    // Восстановление после удаления чёрного узла. x — узел, занявший место удалённого
    // (может быть null = NIL), parent — его родитель.
    private void FixDelete(Node? x, Node? parent)
    {
        while (x != root && ColorOf(x) == Color.Black)
        {
            if (parent == null) break;
            if (x == parent.Left)
            {
                Node? w = parent.Right; // «брат» x
                if (ColorOf(w) == Color.Red)
                {
                    Trace($"FixDelete: брат {w!.Data.Id} красный -> перекраска и левый поворот вокруг {parent.Data.Id}");
                    w.Color = Color.Black;
                    parent.Color = Color.Red;
                    LeftRotate(parent);
                    w = parent.Right;
                }
                if (ColorOf(w?.Left) == Color.Black && ColorOf(w?.Right) == Color.Black)
                {
                    Trace("FixDelete: оба потомка брата чёрные -> перекраска брата в красный, сдвиг вверх");
                    if (w != null) w.Color = Color.Red;
                    x = parent;
                    parent = x.Parent;
                }
                else
                {
                    if (ColorOf(w?.Right) == Color.Black)
                    {
                        Trace($"FixDelete: правый потомок брата чёрный -> правый поворот вокруг брата {w!.Data.Id}");
                        if (w!.Left != null) w.Left.Color = Color.Black;
                        w.Color = Color.Red;
                        RightRotate(w);
                        w = parent.Right;
                    }
                    Trace($"FixDelete: финальная перекраска и левый поворот вокруг {parent.Data.Id}");
                    w!.Color = parent.Color;
                    parent.Color = Color.Black;
                    if (w.Right != null) w.Right.Color = Color.Black;
                    LeftRotate(parent);
                    x = root;
                    parent = null;
                }
            }
            else
            {
                Node? w = parent.Left; // симметричный случай
                if (ColorOf(w) == Color.Red)
                {
                    Trace($"FixDelete: брат {w!.Data.Id} красный -> перекраска и правый поворот вокруг {parent.Data.Id}");
                    w.Color = Color.Black;
                    parent.Color = Color.Red;
                    RightRotate(parent);
                    w = parent.Left;
                }
                if (ColorOf(w?.Right) == Color.Black && ColorOf(w?.Left) == Color.Black)
                {
                    Trace("FixDelete: оба потомка брата чёрные -> перекраска брата в красный, сдвиг вверх");
                    if (w != null) w.Color = Color.Red;
                    x = parent;
                    parent = x.Parent;
                }
                else
                {
                    if (ColorOf(w?.Left) == Color.Black)
                    {
                        Trace($"FixDelete: левый потомок брата чёрный -> левый поворот вокруг брата {w!.Data.Id}");
                        if (w!.Right != null) w.Right.Color = Color.Black;
                        w.Color = Color.Red;
                        LeftRotate(w);
                        w = parent.Left;
                    }
                    Trace($"FixDelete: финальная перекраска и правый поворот вокруг {parent.Data.Id}");
                    w!.Color = parent.Color;
                    parent.Color = Color.Black;
                    if (w.Left != null) w.Left.Color = Color.Black;
                    RightRotate(parent);
                    x = root;
                    parent = null;
                }
            }
        }
        if (x != null) x.Color = Color.Black;
    }

    // ---------- Проверка инвариантов ----------

    // Полная проверка. Возвращает список описаний нарушений (пусто = всё_ok).
    public List<string> Validate()
    {
        var errors = new List<string>();
        if (root == null) return errors;
        if (root.Color != Color.Black)
            errors.Add("Корень дерева не чёрный");
        ValidateBst(root, long.MinValue, long.MaxValue, errors);
        ValidateRedRule(root, errors);
        ValidateBlackHeight(root, errors);
        return errors;
    }

    public bool IsValid() => Validate().Count == 0;

    private static void ValidateBst(Node? node, long min, long max, List<string> errors)
    {
        if (node == null) return;
        int key = node.Data.Id;
        if (key <= min || key >= max)
            errors.Add($"Нарушен порядок BST в узле {key}");
        ValidateBst(node.Left, min, key, errors);
        ValidateBst(node.Right, key, max, errors);
    }

    private static void ValidateRedRule(Node? node, List<string> errors)
    {
        if (node == null) return;
        if (node.Color == Color.Red &&
            (ColorOf(node.Left) == Color.Red || ColorOf(node.Right) == Color.Red))
            errors.Add($"Красный узел {node.Data.Id} имеет красного потомка");
        ValidateRedRule(node.Left, errors);
        ValidateRedRule(node.Right, errors);
    }

    private static int ValidateBlackHeight(Node? node, List<string> errors)
    {
        if (node == null) return 1; // NIL — чёрный
        int left = ValidateBlackHeight(node.Left, errors);
        int right = ValidateBlackHeight(node.Right, errors);
        if (left != right)
            errors.Add($"Разная чёрная высота в поддеревьях узла {node.Data.Id} ({left} vs {right})");
        return left + (node.Color == Color.Black ? 1 : 0);
    }

    // ---------- Статистика ----------

    public int GetHeight() => Height(root);

    private static int Height(Node? node) =>
        node == null ? 0 : 1 + Math.Max(Height(node.Left), Height(node.Right));

    public int CountColor(Color color) => CountColor(root, color);

    private static int CountColor(Node? node, Color color)
    {
        if (node == null) return 0;
        int current = node.Color == color ? 1 : 0;
        return current + CountColor(node.Left, color) + CountColor(node.Right, color);
    }

    public int CountLeaves() => CountLeaves(root);

    private static int CountLeaves(Node? node)
    {
        if (node == null) return 0;
        if (node.Left == null && node.Right == null) return 1;
        return CountLeaves(node.Left) + CountLeaves(node.Right);
    }

    public int MaxDepth() => root == null ? 0 : MaxDepth(root, 0);

    private static int MaxDepth(Node? node, int depth)
    {
        if (node == null) return -1;
        return Math.Max(depth, Math.Max(MaxDepth(node.Left, depth + 1), MaxDepth(node.Right, depth + 1)));
    }

    public double AverageDepth()
    {
        var nodes = InOrderNodes();
        if (nodes.Count == 0) return 0;
        return nodes.Average(DepthOf);
    }

    public Dictionary<ServiceType, int> CountByType()
    {
        var result = new Dictionary<ServiceType, int>();
        foreach (var n in InOrderNodes())
            result[n.Data.Type] = result.GetValueOrDefault(n.Data.Type) + 1;
        return result;
    }
}

// Начальный набор данных (задача 10 / задача 16).
// Порядок вставки подобран так, чтобы возникали перекрашивания,
// левый и правый повороты, а также случаи LR и RL.
