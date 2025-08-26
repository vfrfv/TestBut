using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyMovement _enemyMovement;

    public EnemyMovement EnemyMovement => _enemyMovement;
}
