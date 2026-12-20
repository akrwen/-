namespace Lab03_DynamicProgramming;

public static class MatrixPath
{
   
    public static int[,] CreateCostMatrix() => new int[,]
    {
        { 1, 3, 1, 2 },
        { 2, 1, 2, 3 },
        { 4, 2, 1, 1 },
        { 3, 3, 2, 1 }
    };

    public static int[,] FindMinPath(int[,] cost)
    {
        int rows = cost.GetLength(0);
        int cols = cost.GetLength(1);
        int[,] dp = new int[rows, cols];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (i == 0 && j == 0)
                    dp[i, j] = cost[i, j];
                else if (i == 0)
                    dp[i, j] = dp[i, j - 1] + cost[i, j];
                else if (j == 0)
                    dp[i, j] = dp[i - 1, j] + cost[i, j];
                else
                    dp[i, j] = cost[i, j] + Math.Min(dp[i - 1, j], dp[i, j - 1]);
            }
        }
        return dp;
    }

    public static List<(int Row, int Col)> RestorePath(int[,] dp)
    {
        var path = new List<(int, int)>();
        int i = dp.GetLength(0) - 1;
        int j = dp.GetLength(1) - 1;
        while (true)
        {
            path.Add((i, j));
            if (i == 0 && j == 0)
                break;
            if (i == 0)
                j--;
            else if (j == 0)
                i--;
            else if (dp[i - 1, j] <= dp[i, j - 1])
                i--; 
            else
                j--; 
        }
        path.Reverse();
        return path;
    }

    public static int PathCost(int[,] cost, List<(int Row, int Col)> path)
    {
        int sum = 0;
        foreach (var (r, c) in path)
            sum += cost[r, c];
        return sum;
    }

    public static void PrintMatrix(int[,] cost)
    {
        for (int i = 0; i < cost.GetLength(0); i++)
        {
            for (int j = 0; j < cost.GetLength(1); j++)
                Console.Write($"{cost[i, j],4}");
            Console.WriteLine();
        }
    }

    public static void PrintDp(int[,] dp)
    {
        for (int i = 0; i < dp.GetLength(0); i++)
        {
            for (int j = 0; j < dp.GetLength(1); j++)
                Console.Write($"{dp[i, j],4}");
            Console.WriteLine();
        }
    }

    public static void PrintPath(int[,] cost, List<(int Row, int Col)> path)
    {
        Console.Write("Маршрут: ");
        for (int k = 0; k < path.Count; k++)
        {
            if (k > 0)
                Console.Write(" -> ");
            Console.Write($"({path[k].Row},{path[k].Col})");
        }
        Console.WriteLine();
        Console.WriteLine($"Стоимость маршрута: {PathCost(cost, path)}");
    }
}

