using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameEntryPoint : MonoBehaviour
{
    [SerializeField] private Character _character;
    [SerializeField] private CameraFollow _cameraFollow;
    [SerializeField] private List<Weapon> _weapons;
    [SerializeField] private List<Enemy> _enemyPrefabs;

    [SerializeField] private Image _windowGameOver;

    private WeaponSubstitute _weaponSubstitute;
    private InputService _inputService;
    private WeaponFactor _weaponFactor;
    private WindowManager _windowManager;
    private EnemySpawner _enemySpawner;
    private GameManager _gameManager;

    private void Awake()
    {
        _inputService = new InputService();
        _weaponFactor = new WeaponFactor(_weapons, _character, _inputService);
        _weaponSubstitute = new WeaponSubstitute(_weaponFactor, _character, _inputService);
        _cameraFollow.SetTarget(_character.transform);
        _character.Movement.Initialize(_inputService);
        _enemySpawner = new EnemySpawner(
            _character,
            Camera.main,
            _enemyPrefabs,
            spawnRadius: 20f,
            spawnInterval: 2f,
            maxAttempts: 10
        );
        _windowManager = new WindowManager(_windowGameOver);
        _gameManager = new GameManager(_windowManager, _character);
    }

    private void Update()
    {
        _inputService.TrackClicks();
        _enemySpawner.Tick(Time.deltaTime);
    }

    private void OnDisable()
    {
        _weaponSubstitute.Dispose();
    }
}