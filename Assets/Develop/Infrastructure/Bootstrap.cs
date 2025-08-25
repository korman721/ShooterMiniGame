using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private LossGameRules _lossGameRule;
    [SerializeField] private WinGameRules _winGameRule;

    private GameCycle _gameCycle;

    private void Awake()
    {
        StartCoroutine(Process());
    }

    private IEnumerator Process()
    {
        BootstrapConfig bootstrapConfig = Resources.Load<BootstrapConfig>("Configs/BootstrapConfig");

        Canvas canvasPrefab = Resources.Load<Canvas>("Prefabs/Canvas");
        Canvas mainCanvas = Instantiate(canvasPrefab);

        LoadingWindow loadingWindow = Instantiate(bootstrapConfig.LoadingWindow, mainCanvas.transform);
        loadingWindow.Show();

        MainCharacterConfig mainCharacterConfig = Resources.Load<MainCharacterConfig>("Configs/MainCharacterConfig");
        EnemyConfig enemyConfig = Resources.Load<EnemyConfig>("Configs/EnemyConfig");
        LevelConfig levelConfig = Resources.Load<LevelConfig>("Configs/LevelConfig");
        ShooterConfig shooterConfig = Resources.Load<ShooterConfig>("Configs/ShooterConfig");

        List<IDisposable> allDisposables = new();

        _gameCycle = new GameCycle(
            mainCharacterConfig,
            enemyConfig,
            levelConfig,
            bootstrapConfig,
            shooterConfig,
            mainCanvas,
            this,
            _winGameRule,
            _lossGameRule,
            allDisposables);

        yield return _gameCycle.Prepare();

        loadingWindow.Hide();

        yield return _gameCycle.Launch();
    }

    private void Update() => _gameCycle?.Update(Time.deltaTime);
}