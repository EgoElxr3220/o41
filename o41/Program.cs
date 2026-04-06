internal class Program
{
    private static void Main(string[] args)
    {
        var goldTask = GetPlayerGold();
        var inventoryTask = GetPlayerInventoryCount();
        var levelTask = GetPlayerLevel();
        Task.WhenAll(goldTask, inventoryTask, levelTask);
        Console.WriteLine();
    }

    public static async Task<int> GetPlayerGold()
    {
        Random random = new Random();
        await Task.Delay(random.Next(1000, 3001));
        return 150;
    }
    public static async Task<int> GetPlayerInventoryCount()
    {
        Random random = new Random();
        await Task.Delay(random.Next(1000, 3001));
        return 10;
    }
    public static async Task<int> GetPlayerLevel()
    {
        Random random = new Random();
        await Task.Delay(random.Next(1000, 3001));
        return 15;
    }
}