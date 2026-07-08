namespace WardrobeInventory.Contracts;

public interface ICRUDService<T>
{
    public List<T> List();

    public T? GetById(int id);

    public T Create(T data);

    public T? Update(int id , T data);

    public void DeleteById(int id);

}
