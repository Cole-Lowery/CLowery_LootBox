namespace BlazorLootGenerator.Models;

public class Gear : Item
{
    public int Defense { get; set; }

    public Gear(string name, Rarity rarity) : base(name, rarity)
    {
        Defense = CalculateDefense(rarity);
    }

    private int CalculateDefense(Rarity rarity)
    {
        return Math.Max(1, rarity switch
        {
            Rarity.Common => Random.Shared.Next(1, 8),
            Rarity.Uncommon => Random.Shared.Next(6, 15),
            Rarity.Rare => Random.Shared.Next(13, 28),
            Rarity.Epic => Random.Shared.Next(25, 50),
            Rarity.Legendary => Random.Shared.Next(45, 85),
            _ => 1
        });
    }
}