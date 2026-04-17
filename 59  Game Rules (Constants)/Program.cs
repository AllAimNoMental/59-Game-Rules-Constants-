public class Program
{
    static void Main()
    {
        GameRules.Rules();
        int number = GameRules.MAX_LEVEL;
        number = 100;



    }
}
public class GameRules()
{
    public const int MAX_LEVEL = 50;

    public const int STARTING_HEALTH = 100;

   public const int MAX_INVENTORY = 20;

    public static void Rules()
    {
        Console.WriteLine("Games Rules: ");
        Console.WriteLine($"Max level: {MAX_LEVEL}");
        Console.WriteLine($"Starting health: {STARTING_HEALTH}");
        Console.WriteLine($"Max inventory: {MAX_INVENTORY}");
        
    }
}