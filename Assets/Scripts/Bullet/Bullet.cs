using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed = 20f;
    [SerializeField] private float _lifetime = 3f;
    [SerializeField] private int _damage;

    private Weapon _gun;
    private float _timer;

    public Weapon Gun=> _gun;

    public void SetGun(Weapon gun)
    {
        _gun = gun;
    }

    private void OnEnable()
    {
        _timer = _lifetime;
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * _speed * Time.deltaTime);

        _timer -= Time.deltaTime;

        if (_timer <= 0f && _gun != null)
        {
            _gun.ReturnBullet(this);
        }
    }
}