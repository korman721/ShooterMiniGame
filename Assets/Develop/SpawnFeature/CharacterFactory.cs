using UnityEngine;

public class CharacterFactory
{
    private ControllersUpdateService _controllersUpdateService;
    private ControllersFactory _controllersFactory;

    public CharacterFactory(
        ControllersUpdateService controllersUpdateService,
        ControllersFactory controllersFactory)
    {
        _controllersUpdateService = controllersUpdateService;
        _controllersFactory = controllersFactory;
    }

    public MainCharacter GetCharacter(
        LevelConfig levelConfig,
        MainCharacterConfig characterConfig,
        ShooterConfig shooterConfig,
        IInputDirection inputDirection,
        IInputKeyDown inputKeyDown)
    {
        MainCharacter mainCharacter = Object.Instantiate(characterConfig.Prefab, levelConfig.MainCharacterSpawnPoint, Quaternion.identity);

        RigidbodyDirectionalMover mainDirectionalMover = new RigidbodyDirectionalMover(characterConfig.MoveSpeed, mainCharacter.GetComponent<Rigidbody>());
        TransformDirectionRotator mainDirectionRotator = new TransformDirectionRotator(characterConfig.RotationSpeed, mainCharacter.transform);
        MonoBulletShooterTool shooterTool = new MonoBulletShooterTool(mainCharacter.ShootPosition, shooterConfig.BulletForce, shooterConfig.Prefab);
        Health mainHealth = new Health(characterConfig.Health);

        CompositController mainCharacterController = _controllersFactory.GetMainCharacterController(
            mainCharacter,
            inputDirection,
            inputKeyDown);

        mainCharacterController.Enable();
        _controllersUpdateService.Add(mainCharacterController, () => mainCharacter.IsDead);

        mainCharacter.Initialize(mainDirectionalMover, mainDirectionRotator, shooterTool, mainHealth);

        return mainCharacter;
    }
}
