namespace BlazorLootGenerator.Models;

public class Item
{
    public string Name { get; set; }
    public Rarity Rarity { get; set; }
    public int GoldValue { get; set; }

    public Item(string name, Rarity rarity)
    {
        Name = name;
        Rarity = rarity;
        GoldValue = CalculateGoldValue(rarity);
    }

    private int CalculateGoldValue(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.Common => Random.Shared.Next(5, 15),
            Rarity.Uncommon => Random.Shared.Next(15, 35),
            Rarity.Rare => Random.Shared.Next(35, 75),
            Rarity.Epic => Random.Shared.Next(75, 150),
            Rarity.Legendary => Random.Shared.Next(150, 300),
            _ => 10
        };
    }
}