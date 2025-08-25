using System;

public interface IReadonlyReactiveVariable<T>
{
    event Action<T> Changed;

    T Value { get;}
}
