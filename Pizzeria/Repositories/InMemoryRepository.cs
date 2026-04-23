using hello_world.Pizzeria.Exceptions;

namespace hello_world.Pizzeria.Repositories;

/// <summary>
/// Repositorio genérico en memoria. Usa un Dictionary para indexar por clave.
/// </summary>
public abstract class InMemoryRepository<TEntity, TKey> : IRepository<TEntity, TKey>
    where TKey : notnull
{
    protected readonly Dictionary<TKey, TEntity> _items = new();
    protected abstract TKey GetKey(TEntity entity);
    protected abstract string TipoEntidad { get; }

    public virtual void Add(TEntity entity)
    {
        var key = GetKey(entity);
        if (_items.ContainsKey(key))
            throw new EntidadDuplicadaException(TipoEntidad, key.ToString() ?? "");
        _items[key] = entity;
    }

    public virtual void Remove(TKey key)
    {
        if (!_items.Remove(key))
            throw new EntidadNoEncontradaException(TipoEntidad, key.ToString() ?? "");
    }

    public virtual TEntity? GetById(TKey key) =>
        _items.TryGetValue(key, out var v) ? v : default;

    public virtual bool Exists(TKey key) => _items.ContainsKey(key);

    public virtual IReadOnlyCollection<TEntity> GetAll() => _items.Values;
}
