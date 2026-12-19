namespace Museum.Common;

public class CrudService<T> : ICrudService<T> where T : IEntity
{
    private readonly Dictionary<Guid, T> _items = new();

    public void Create(T element)
    {
        _items.Add(element.Id, element);
    }

    public T Read(Guid id)
    {
        return _items[id];
    }

    public IEnumerable<T> ReadAll()
    {
        return _items.Values;
    }

    public void Update(T element)
    {
        if (!_items.ContainsKey(element.Id))
            throw new KeyNotFoundException("Елемент не знайдено");
        _items[element.Id] = element;
    }

    public void Remove(T element)
    {
        _items.Remove(element.Id);
    }
}
