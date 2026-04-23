namespace hello_world.Pizzeria.Repositories;

public interface IRepository<TEntity, TKey> where TKey : notnull
{
    void Add(TEntity entity);
    void Remove(TKey key);
    TEntity? GetById(TKey key);
    bool Exists(TKey key);
    IReadOnlyCollection<TEntity> GetAll();
}
