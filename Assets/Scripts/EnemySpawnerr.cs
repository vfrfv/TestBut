using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner
{
    private Character _player;
    private Camera _camera;
    private List<Enemy> _enemyPrefabs;
    private float _spawnRadius;
    private float _spawnInterval;
    private int _maxAttempts;

    private float _timer;

    public EnemySpawner(Character player, Camera camera, List<Enemy> enemyPrefabs,
        float spawnRadius = 20f, float spawnInterval = 2f, int maxAttempts = 10)
    {
        _player = player;
        _camera = camera;
        _enemyPrefabs = enemyPrefabs;
        _spawnRadius = spawnRadius;
        _spawnInterval = spawnInterval;
        _maxAttempts = maxAttempts;
        _timer = 0f;
    }

    public void Tick(float deltaTime)
    {
        _timer += deltaTime;
        if (_timer >= _spawnInterval)
        {
            _timer = 0f;
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        for (int i = 0; i < _maxAttempts; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle.normalized * _spawnRadius;
            Vector3 spawnPos = _player.transform. position + new Vector3(randomCircle.x, 0, randomCircle.y);

            spawnPos.y = _player.transform.position.y;

            Vector3 viewportPos = _camera.WorldToViewportPoint(spawnPos);
            bool isVisible = viewportPos.x > 0 && viewportPos.x < 1 &&
                             viewportPos.y > 0 && viewportPos.y < 1 &&
                             viewportPos.z > 0;

            if (!isVisible)
            {
                int index = Random.Range(0, _enemyPrefabs.Count);

                Enemy enemy = Object.Instantiate(_enemyPrefabs[index], spawnPos, Quaternion.identity);
                enemy.EnemyMovement.Initialize(_player);
                return;
            }
        }
    }
}