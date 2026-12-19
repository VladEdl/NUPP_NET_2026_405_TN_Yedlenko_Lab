using System.Collections;
using System.Collections.Concurrent;
using System.Text.Json;

namespace Museum.Common;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : IEntity
{
    private readonly ConcurrentDictionary<Guid, T> _items = new();
    private readonly SemaphoreSlim _fileLock = new(1, 1);

    public string FilePath { get; }

    public CrudServiceAsync(string filePath)
    {
        FilePath = filePath;
    }

    public Task<bool> CreateAsync(T element)
    {
        return Task.FromResult(_items.TryAdd(element.Id, element));
    }

    public Task<T> ReadAsync(Guid id)
    {
        if (!_items.TryGetValue(id, out var element))
            throw new KeyNotFoundException("Елемент не знайдено");
        return Task.FromResult(element);
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        return Task.FromResult<IEnumerable<T>>(_items.Values);
    }

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        IEnumerable<T> result = _items.Values
            .OrderBy(x => x.Id)
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<bool> UpdateAsync(T element)
    {
        if (!_items.TryGetValue(element.Id, out var current))
            return Task.FromResult(false);
        return Task.FromResult(_items.TryUpdate(element.Id, element, current));
    }

    public Task<bool> RemoveAsync(T element)
    {
        return Task.FromResult(_items.TryRemove(element.Id, out _));
    }

    public async Task<bool> SaveAsync()
    {
        await _fileLock.WaitAsync();
        try
        {
            await using var stream = File.Create(FilePath);
            await JsonSerializer.SerializeAsync(stream, _items.Values);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _items.Values.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
