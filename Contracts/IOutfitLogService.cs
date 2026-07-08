namespace WardrobeInventory.Contracts;

using WardrobeInventory.Models;

public interface IOutfitLogService
{
    Task<List<OutfitLog>> ListAsync();

    Task<OutfitLog> CreateTodayOutfitLogAsync(Dictionary<string, Clothes> recommendedByCategory);
}

