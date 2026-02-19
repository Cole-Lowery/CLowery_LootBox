using BlazorLootGenerator.Models;

namespace BlazorLootGenerator.Services;

public class WeaponGenerator
{
    private readonly string[] _weaponNames = 
    {
        "Sword", "Axe", "Dagger", "Mace", "Spear", "Bow", "Crossbow", 
        "Staff", "Wand", "Hammer", "Scythe", "Katana", "Rapier", "Halberd"
    };

    private readonly string[] _prefixes = 
    {
        "Rusty", "Sharp", "Ancient", "Cursed", "Blessed", "Flaming", 
        "Frozen", "Venomous", "Thunder", "Shadow", "Divine", "Infernal"
    };

    public IEnumerable<Weapon> GenerateWeaponDrop(int amount = 1)
    {
        var weapons = new List<Weapon>();

        for (int i = 0; i < amount; i++)
        {
            var rarity = GenerateRandomRarity();
            var weaponName = GenerateWeaponName(rarity);
            weapons.Add(new Weapon(weaponName, rarity));
        }

        return weapons;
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

    private string GenerateWeaponName(Rarity rarity)
    {
        var weapon = _weaponNames[Random.Shared.Next(_weaponNames.Length)];
        
        if (rarity == Rarity.Common)
        {
            return weapon;
        }

        var prefix = _prefixes[Random.Shared.Next(_prefixes.Length)];
        return $"{prefix} {weapon}";
    }
}