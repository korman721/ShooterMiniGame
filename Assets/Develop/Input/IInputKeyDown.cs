using System;

public interface IInputKeyDown : IUpdateInput
{
    event Action PressedKey;
}
