using BlazorLootGenerator.Models;

namespace BlazorLootGenerator.Services;

public class GearGenerator
{
    private readonly string[] _gearNames = 
    {
        "Helmet", "Chestplate", "Leggings", "Boots", "Gloves", 
        "Shield", "Cloak", "Belt", "Bracers", "Pauldrons"
    };

    private readonly string[] _prefixes = 
    {
        "Leather", "Iron", "Steel", "Mithril", "Dragon", "Elven", 
        "Dwarven", "Reinforced", "Enchanted", "Celestial", "Demonic"
    };

    public IEnumerable<Gear> GenerateGearDrop(int amount = 1)
    {
        var gearItems = new List<Gear>();

        for (int i = 0; i < amount; i++)
        {
            var rarity = GenerateRandomRarity();
            var gearName = GenerateGearName(rarity);
            gearItems.Add(new Gear(gearName, rarity));
        }

        return gearItems;
    }

    private Rarity GenerateRandomRarity()
    {
        var roll = Random.Shared.Next(100);
        return roll switch
        {
            < 50 => Rarity.Common,
            < 75 => Rarity.Uncommon,
            < 90 => Rarity.Rare,
            < 98 => Rarity.Epic,
            _ => Rarity.Legendary
        };
    }

    private string GenerateGearName(Rarity rarity)
    {
        var gear = _gearNames[Random.Shared.Next(_gearNames.Length)];
        
        if (rarity == Rarity.Common)
        {
            return gear;
        }

        var prefix = _prefixes[Random.Shared.Next(_prefixes.Length)];
        return $"{prefix} {gear}";
    }
}