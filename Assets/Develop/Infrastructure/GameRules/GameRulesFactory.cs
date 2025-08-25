using System;
using UnityEngine;

public class GameRulesFactory 
{
    private LevelConfig _levelConfig;
    private MonoDestroyable _mainCharacter;
    private MonoBehaviour _coroutineRunner;
    private IReadonlyReactiveList _reactiveList;
    private Canvas _mainCanvas;

    public GameRulesFactory(
        LevelConfig levelConfig,
        MonoDestroyable mainCharacter,
        MonoBehaviour coroutineRunner,
        IReadonlyReactiveList reactiveList,
        Canvas mainCanvas)
    {
        _levelConfig = levelConfig;
        _mainCharacter = mainCharacter;
        _coroutineRunner = coroutineRunner;
        _reactiveList = reactiveList;
        _mainCanvas = mainCanvas;
    }

    public IGameRule GetLossGameRule(LossGameRules lossGameRules)
    {
        switch (lossGameRules)
        {
            case LossGameRules.MainCharacterRule:
                return new LossGameRuleMainCharacterDie(_mainCharacter);

            case LossGameRules.EnemiesToMuchRule:
                return new LossGameRuleEnemiesToMuch(_levelConfig.EnemiesSpawnedToLoss, _reactiveList);

            default:
                throw new InvalidOperationException("No Game Rule");
        }
    }

    public IGameRule GetWinGameRule(WinGameRules winGameRule)
    {
        switch (winGameRule)
        {
            case WinGameRules.TimerEndRule:
                return new WinGameRuleTimerEnd(_levelConfig.TimeToWinMainCharacter, _coroutineRunner, _levelConfig.WinTimer, _mainCanvas);

            case WinGameRules.KillEnoughEnemiesRule:
                return new WinGameRuleKillEnoughEnemies(_reactiveList, _levelConfig.EnemiesKilledToWin);

            default:
                throw new InvalidOperationException("No Game Rule");
        }
    }
}
