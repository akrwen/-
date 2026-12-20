namespace Lab04_DSU;

public enum DsuMode
{
    Basic,            
    PathCompression,   
    UnionBySize,       
    UnionByRank,       
    SizeAndCompression  
}



public class DisjointSet
{
    private readonly int[] parent;
    private readonly int[]? size;
    private readonly int[]? rank;
    private readonly DsuMode mode;

    public int Steps { get; private set; }
    public int components { get; private set; }
    public int Count => parent.Length;

    public DisjointSet(int n, DsuMode mode = DsuMode.Basic)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        this.mode = mode;
        parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i; 
        if (mode is DsuMode.UnionBySize or DsuMode.SizeAndCompression)
            size = Enumerable.Repeat(1, n).ToArray();
        if (mode == DsuMode.UnionByRank)
            rank = new int[n];
        components = n;
    }

    public void ResetSteps() => Steps = 0;

    public int Find(int x)
    {
        if (mode is DsuMode.PathCompression or DsuMode.SizeAndCompression)
        {
            
            if (parent[x] != x)
            {
                Steps++;
                parent[x] = Find(parent[x]);
            }
            return parent[x];
        }
        int root = x;
        while (parent[root] != root)
        {
            root = parent[root];
            Steps++;
        }
        return root;
    }

    public bool Union(int x, int y)
    {
        int a = Find(x), b = Find(y);
        if (a == b) return false;
        switch (mode)
        {
            case DsuMode.UnionBySize:
            case DsuMode.SizeAndCompression:
                if (size![a] < size[b])
                {
                    int temp = a;
                    a = b;
                    b = temp;
                }
                parent[b] = a;
                size[a] += size[b];
                break;
            case DsuMode.UnionByRank:
                if (rank![a] < rank[b]) parent[a] = b;
                else if (rank[a] > rank[b]) parent[b] = a;
                else { parent[b] = a; rank[a]++; } 
                break;
            default:
                parent[b] = a;
                break;
        }
        components--;
        return true;
    }

    public bool Connected(int x, int y) => Find(x) == Find(y);

 
    public int GetDepth(int x)
    {
        int depth = 0;
        while (parent[x] != x)
        {
            x = parent[x];
            depth++;
        }
        return depth;
    }

    public int GetMaxDepth()
    {
        int max = 0;
        for (int i = 0; i < parent.Length; i++)
            max = Math.Max(max, GetDepth(i));
        return max;
    }

    public int CountSets()
    {
        int count = 0;
        for (int i = 0; i < parent.Length; i++)
            if (parent[i] == i) count++;
        return count;
    }

    public int GetSize(int x)
    {
        if (size is null) throw new InvalidOperationException("Режим не использует объединение по размеру.");
        return size[Find(x)];
    }

    public int? GetSizeRaw(int i) => size?[i];
    public int? GetRankRaw(int i) => rank?[i];

    public Dictionary<int, List<int>> GetGroups()
    {
        var groups = new Dictionary<int, List<int>>();
        for (int i = 0; i < parent.Length; i++)
        {
            int root = Find(i);
            if (!groups.TryGetValue(root, out var list))
                groups[root] = list = new List<int>();
            list.Add(i);
        }
        return groups;
    }

    public void PrintParents() =>
        Console.WriteLine("parent: " + string.Join(" ", parent));

    public void PrintSets()
    {
        foreach (var (root, members) in GetGroups().OrderBy(kv => kv.Key))
            Console.WriteLine($"  корень {root}: {{{string.Join(",", members)}}}");
    }
}

