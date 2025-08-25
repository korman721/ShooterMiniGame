using UnityEngine;

public class ControllersFactory
{
    public CompositController GetMainCharacterController(
        MainCharacter character,
        IInputDirection inputnputDirection,
        IInputKeyDown inputKeyDown)
    {
        return new CompositController(
            new PlayerMovementDirectionController(character, inputnputDirection),
            new PlayerRotatableDirectionController(character, inputnputDirection),
            new PlayerShooterController(character, inputKeyDown));
    }

    public CompositController GetEnemyController(
        Enemy enemy,
        MonoBehaviour coroutineRunner,
        float timeToCangeDirection)
    {
        return new CompositController(
            new EnemyMovementController(enemy, enemy, coroutineRunner, timeToCangeDirection),
            new AlongMovableVelocityRotatableController(enemy, enemy));
    }
}
