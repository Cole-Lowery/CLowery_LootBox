namespace BlazorLootGenerator.Models;

public class Weapon : Item
{
    public int Damage { get; set; }

    public Weapon(string name, Rarity rarity) : base(name, rarity)
    {
        Damage = CalculateDamage(rarity);
    }

    private int CalculateDamage(Rarity rarity)
    {
        return Math.Max(1, rarity switch
        {
            Rarity.Common => Random.Shared.Next(1, 10),
            Rarity.Uncommon => Random.Shared.Next(8, 20),
            Rarity.Rare => Random.Shared.Next(18, 35),
            Rarity.Epic => Random.Shared.Next(32, 60),
            Rarity.Legendary => Random.Shared.Next(55, 100),
            _ => 1
        });
    }
}