namespace WardrobeInventory.Contracts;

public interface ICRUDAsyncService<T>
{
    public Task<List<T>> ListAsync();

    public Task<T>? GetByIdAsync(int id);

    public Task<T> CreateAsync(T data);

    public Task<T>? UpdateAsync(int id , T data);

    public Task DeleteByIdAsync(int id);

}
