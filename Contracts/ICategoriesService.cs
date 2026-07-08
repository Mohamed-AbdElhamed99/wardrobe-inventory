using WardrobeInventory.Models;

namespace WardrobeInventory.Contracts;

public interface ICategoriesService : ICRUDService<Category>
{
    public List<Category> List();

    public Category? GetById(int id);

    public Category Create(Category data);

    public Category? Update(int id, Category data);

    public void DeleteById(int id);
}
