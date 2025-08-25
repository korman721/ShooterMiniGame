using System;
using UnityEngine;

public class KeyboardInputKeyDown : IInputKeyDown
{
    private const KeyCode ShootKey = KeyCode.F;

    public event Action PressedKey;

    public void Update()
    {
        if (Input.GetKeyDown(ShootKey))
            PressedKey?.Invoke();
    }
}
