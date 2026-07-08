using WardrobeInventory.Contracts;
using WardrobeInventory.Data;
using WardrobeInventory.Models;

namespace WardrobeInventory.Services;

public class CategoriesService : ICategoriesService
{
    private WardrobeDbContext _dbContext;
    public CategoriesService(WardrobeDbContext dbContext)
    {
        this._dbContext = dbContext;
    }

    public List<Category> List()
    {
        return this._dbContext.Categories.OrderBy(c => c.DisplayOrder).ToList();
    }

    public Category? GetById(int id)
    {
        return this._dbContext.Categories.Find(id);
    }

    public Category Create(Category data)
    {
        _dbContext.Categories.Add(data);
        _dbContext.SaveChanges();
        return data;
    }

    public Category? Update(int id, Category data)
    {
        var existing = _dbContext.Categories.Find(id);

        if (existing is null)
        {
            return null;
        }

        existing.Name = data.Name;

        _dbContext.SaveChanges();
        return existing;
    }

    public void DeleteById(int id)
    {
        var existing = _dbContext.Categories.Find(id);

        if (existing is null)
        {
            return;
        }

        _dbContext.Categories.Remove(existing);
        _dbContext.SaveChanges();
    }
}
