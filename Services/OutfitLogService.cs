using Microsoft.EntityFrameworkCore;
using WardrobeInventory.Contracts;
using WardrobeInventory.Data;
using WardrobeInventory.Models;

namespace WardrobeInventory.Services;

public class OutfitLogService : IOutfitLogService
{
    private readonly WardrobeDbContext _context;

    public OutfitLogService(WardrobeDbContext Context)
    {
        this._context = Context;
    }

    public async Task<List<OutfitLog>> ListAsync()
    {
        return await _context.OutfitLogs
            .Include(ol => ol.OutfitLogClothes)
            .ThenInclude(olc => olc.Clothes)
            .ToListAsync();
    }

    public async Task<OutfitLog> CreateTodayOutfitLogAsync(Dictionary<string, Clothes> recommendedByCategory)
    {
        var outfitLog = new OutfitLog
        {
            Date = DateTime.Today,
            OutfitLogClothes = recommendedByCategory.Values
                .Select(clothes => new OutfitLogClothes { ClothesId = clothes.Id })
                .ToList()
        };

        _context.OutfitLogs.Add(outfitLog);
        await _context.SaveChangesAsync();

        return outfitLog;
    }
}

