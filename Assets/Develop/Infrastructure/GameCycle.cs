using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameCycle
{
    private const string LossMessage = "You Loss";
    private const string WinMessage = "You Win";

    private IGameRule _winGameRule;
    private IGameRule _lossGameRule;

    private WinGameRules _winGameRuleType;
    private LossGameRules _lossGameRuleType;

    private MainCharacterConfig _mainCharacterConfig;
    private EnemyConfig _enemyConfig;
    private LevelConfig _levelConfig;
    private BootstrapConfig _bootstrapConfig;
    private ShooterConfig _shooterConfig;
    private Canvas _mainCanvas;
    private MonoBehaviour _coroutineRunner;

    private ControllersUpdateService _controllersUpdateService;
    private EnemiesUpdateService _enemiesUpdateService;

    private List<IDisposable> _disposables;

    public GameCycle(
        MainCharacterConfig mainCharacterConfig,
        EnemyConfig enemyConfig,
        LevelConfig levelConfig,
        BootstrapConfig bootstrapConfig,
        ShooterConfig shooterConfig,
        Canvas mainCanvas,
        MonoBehaviour coroutineRunner,
        WinGameRules winGameRuleType,
        LossGameRules lossGameRuleType,
        List<IDisposable> allDisposables)
    {
        _mainCharacterConfig = mainCharacterConfig;
        _enemyConfig = enemyConfig;
        _levelConfig = levelConfig;
        _bootstrapConfig = bootstrapConfig;
        _shooterConfig = shooterConfig;
        _mainCanvas = mainCanvas;
        _coroutineRunner = coroutineRunner;
        _winGameRuleType = winGameRuleType;
        _lossGameRuleType = lossGameRuleType;
    }

    public IEnumerator Prepare()
    {
        yield return SceneManager.LoadSceneAsync(_bootstrapConfig.LevelName, LoadSceneMode.Additive);
    }

    public IEnumerator Launch()
    {
        _controllersUpdateService = new ControllersUpdateService();
        _enemiesUpdateService = new EnemiesUpdateService();
        ControllersFactory controllersFactory = new ControllersFactory();

        KeyboardInputDirection keyboardInputDirection = new KeyboardInputDirection();
        KeyboardInputKeyDown keyboardInputKeyDown = new KeyboardInputKeyDown();

        CharacterFactory characterFactory = new CharacterFactory(_controllersUpdateService, controllersFactory);
        EnemyFactory enemyFactory = new EnemyFactory(_controllersUpdateService, controllersFactory);

        MainCharacter mainCharacter = characterFactory.GetCharacter(_levelConfig, _mainCharacterConfig, _shooterConfig, keyboardInputDirection, keyboardInputKeyDown);
        EnemiesSpawner enemiesSpawner = new EnemiesSpawner(_levelConfig, enemyFactory, _enemyConfig, _enemiesUpdateService, _coroutineRunner);

        GameRulesFactory gameRulesFactory = new GameRulesFactory(_levelConfig, mainCharacter, _coroutineRunner, _enemiesUpdateService.Enemies, _mainCanvas);

        _winGameRule = gameRulesFactory.GetWinGameRule(_winGameRuleType);
        _lossGameRule = gameRulesFactory.GetLossGameRule(_lossGameRuleType);

        _winGameRule.GameRoolComplete += OnWinGame;
        _lossGameRule.GameRoolComplete += OnLossGame;

        _disposables = new List<IDisposable>() { enemiesSpawner, _winGameRule as IDisposable, _lossGameRule as IDisposable };

        yield return null;
    }

    public void Update(float deltaTime)
    {
        _controllersUpdateService?.Update(deltaTime);
        _enemiesUpdateService?.Update(deltaTime);
    }

    private void OnLossGame()
    {
        Debug.Log(LossMessage);
        GameEnded();
    }

    private void OnWinGame()
    {
        Debug.Log(WinMessage);
        GameEnded();
    }

    private void GameEnded()
    {
        _winGameRule.GameRoolComplete -= OnWinGame;
        _lossGameRule.GameRoolComplete -= OnLossGame;

        foreach (IDisposable disposable in _disposables)
            disposable.Dispose();

        SceneManager.LoadScene(_bootstrapConfig.GameEndSceneName, LoadSceneMode.Single);
    }
}
