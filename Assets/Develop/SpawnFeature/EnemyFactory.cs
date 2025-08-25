using UnityEngine;

public class EnemyFactory
{
    private ControllersUpdateService _controllersUpdateService;
    private ControllersFactory _controllersFactory;

    public EnemyFactory(
        ControllersUpdateService controllersUpdateService,
        ControllersFactory controllersFactory)
    {
        _controllersUpdateService = controllersUpdateService;
        _controllersFactory = controllersFactory;
    }

    public Enemy GetEnemy(
        EnemyConfig enemyConfig,
        Vector3 spawnPosition,
        MonoBehaviour coroutineRunner)
    {
        Enemy enemy = Object.Instantiate(enemyConfig.Prefab, spawnPosition, Quaternion.identity);

        RigidbodyDirectionalMover enemyDirectionalMover = new RigidbodyDirectionalMover(enemyConfig.MoveSpeed, enemy.GetComponent<Rigidbody>());
        TransformDirectionRotator enemyDirectionRotator = new TransformDirectionRotator(enemyConfig.RotationSpeed, enemy.transform);
        Health enemyHealth = new Health(enemyConfig.Health);

        CompositController enemyController = _controllersFactory.GetEnemyController(
            enemy,
            coroutineRunner,
            enemyConfig.TimeToChangeDirection);

        enemyController.Enable();
        _controllersUpdateService.Add(enemyController, () => enemy.IsDead);

        enemy.Initialize(enemyDirectionalMover, enemyDirectionRotator, enemyHealth, enemyConfig.Damage);

        return enemy;
    }
}
