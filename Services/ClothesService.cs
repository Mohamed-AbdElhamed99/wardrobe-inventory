using Microsoft.EntityFrameworkCore;
using WardrobeInventory.Contracts;
using WardrobeInventory.Data;
using WardrobeInventory.Models;

namespace WardrobeInventory.Services;

public class ClothesService : IClothesService
{
    private readonly WardrobeDbContext _context;

    public ClothesService(WardrobeDbContext context)
    {
        _context = context;
    }

    public async Task<List<Clothes>> ListAsync()
    {
        return await _context.Clothes
            .Include(c => c.Category)
            .ToListAsync();
    }

    public async Task<Clothes?> GetByIdAsync(int id)
    {
        return await _context.Clothes
            .Include(c => c.Category)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Clothes> CreateAsync(Clothes data)
    {
        _context.Clothes.Add(data);
        await _context.SaveChangesAsync();
        return data;
    }

    public async Task<Clothes?> UpdateAsync(int id, Clothes data)
    {
        var item = await _context.Clothes.FindAsync(id);
        if (item == null) return null;

        item.CategoryId = data.CategoryId;
        item.Name = data.Name;
        item.Color = data.Color;
        item.Brand = data.Brand;
        item.ImagePath = data.ImagePath;

        await _context.SaveChangesAsync();
        return item;
    }

    public async Task DeleteByIdAsync(int id)
    {
        var item = await _context.Clothes.FindAsync(id);
        if (item != null)
        {
            _context.Clothes.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Clothes?> GetRandomByCategoryIdAsync(int CategoryId)
    {
        var yesterday = DateTime.Today.AddDays(-1);

        var availableClothes = await _context.Clothes
            .Where(c => c.CategoryId == CategoryId)
            .Where(c => !_context.OutfitLogClothes
                .Any(olc => olc.ClothesId == c.Id && olc.OutfitLog.Date == yesterday))
            .ToListAsync();

        if (availableClothes.Count == 0)
            return null;

        var random = new Random();
        return availableClothes[random.Next(availableClothes.Count)];
    }
}