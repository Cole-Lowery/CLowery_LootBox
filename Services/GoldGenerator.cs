namespace BlazorLootGenerator.Services;

public class GoldGenerator
{
    public int GenerateGoldDrop(int min, int max)
    {
        return Random.Shared.Next(min, max + 1);
    }
}