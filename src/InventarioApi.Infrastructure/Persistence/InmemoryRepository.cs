using System.Collections.Concurrent;
using InventarioApi.Domain.Interfaces;

namespace InventarioApi.Infrastructure.Persistence;

public class InMemoryRepository<T> : IRepository<T> where T : class
{
    private readonly ConcurrentDictionary<Guid, T> _store = new();

    public Task<IEnumerable<T>> GetAllAsync() => Task.FromResult(_store.Values.AsEnumerable());

    public Task<T?> GetByIdAsync(Guid id)
    {
        _store.TryGetValue(id, out var entity);
        return Task.FromResult(entity);
    }

    public Task AddAsync(T entity)
    {
        var id = ObtenerId(entity);
        _store[id] = entity;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(T entity)
    {
        var id = ObtenerId(entity);
        if (_store.ContainsKey(id))
            _store[id] = entity;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        _store.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    private static Guid ObtenerId(T entity)
    {
        var prop = typeof(T).GetProperty("Id") 
                   ?? throw new InvalidOperationException($"La entidad {typeof(T).Name} debe tener una propiedad Id.");
        return (Guid)prop.GetValue(entity)!;
    }
}
