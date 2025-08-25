public interface IHealthView<T> 
{
    IReadonlyReactiveVariable<T> CurrentHealth { get; }

    T MaxHealth { get; }
}
