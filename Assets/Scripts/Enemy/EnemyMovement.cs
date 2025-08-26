using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 3f;

    private Character _target;

    private void Update()
    {
        if (_target == null)
            return;

        Vector3 direction = _target.transform.position - transform.position;
        direction.y = 0;


        transform.position += direction.normalized * _moveSpeed * Time.deltaTime;
        transform.LookAt(_target.transform.position);

    }

    public void Initialize(Character character)
    {
        _target = character;
    }
}