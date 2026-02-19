using BlazorLootGenerator.Models;

namespace BlazorLootGenerator.Services;

public class InventoryManager
{
    private static List<Item> _inventory = new();
    private static int _totalGold = 0;

    public bool InventoryHasSpace => _inventory.Count < 10;

    public int TotalGold => _totalGold;

    public bool AddItem(Item item)
    {
        if (_inventory.Count >= 10)
        {
            return false;
        }

        _inventory.Add(item);
        return true;
    }

    public void RemoveItem(Item item)
    {
        _inventory.Remove(item);
    }

    public void AddGold(int amount)
    {
        _totalGold += amount;
    }

    public IEnumerable<Item> GetAllItems()
    {
        return new List<Item>(_inventory);
    }
}