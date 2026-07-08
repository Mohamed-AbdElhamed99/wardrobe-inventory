using Microsoft.EntityFrameworkCore;
using WardrobeInventory.Models;

namespace WardrobeInventory.Contracts;

public interface IClothesService : ICRUDAsyncService<Clothes>
{
    Task<List<Clothes>> ListAsync();
    Task<Clothes?> GetByIdAsync(int id);
    Task<Clothes> CreateAsync(Clothes data);
    Task<Clothes?> UpdateAsync(int id, Clothes data);
    Task DeleteByIdAsync(int id);
    Task<Clothes> GetRandomByCategoryIdAsync(int CategoryId);
}
