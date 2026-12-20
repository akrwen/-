namespace lr1;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CoinsTask.Run();
        SortTask.Run();
        SchedulerTask.Run();
    }
}
