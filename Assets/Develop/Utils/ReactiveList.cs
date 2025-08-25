using System;
using System.Collections.Generic;

public class ReactiveList<T> : IReadonlyReactiveList
{
    public event Action<int> Added;
    public event Action<int> Removed;

    private List<T> _items = new List<T>();

    public IList<T> Items => _items;

    public void Add(T item)
    {
        _items.Add(item);
        Added?.Invoke(_items.Count);
    }

    public void Remove(T item)
    {
        _items.Remove(item);
        Removed?.Invoke(_items.Count);
    }
}
