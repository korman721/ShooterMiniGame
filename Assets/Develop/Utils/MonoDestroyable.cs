using System;
using UnityEngine;

public abstract class MonoDestroyable : MonoBehaviour
{
    public event Action Died;
    public bool IsDead { get; private set; } = false;

    public void Destroyed()
    {
        Destroy(gameObject);

        Died?.Invoke();
        IsDead = true;
    }
}
