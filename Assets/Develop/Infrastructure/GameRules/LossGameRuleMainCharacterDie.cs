using System;
using UnityEngine;

public class LossGameRuleMainCharacterDie : IGameRule, IDisposable
{
    public event Action GameRoolComplete;

    private MonoDestroyable _mainCharacter;

    public LossGameRuleMainCharacterDie(MonoDestroyable mainCharacter)
    {
        Debug.Log("If Main Character Die, You Loss");

        _mainCharacter = mainCharacter;

        _mainCharacter.Died += OnMainCharacterDied;
    }

    public void Dispose() => _mainCharacter.Died -= OnMainCharacterDied;

    private void OnMainCharacterDied() => GameRoolComplete?.Invoke();
}
