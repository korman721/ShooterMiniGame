using System;

public interface IReadonlyReactiveList
{
    event Action<int> Added;
    event Action<int> Removed;
}
