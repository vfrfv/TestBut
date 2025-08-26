using System.Collections.Generic;
using UnityEngine;

public abstract class Weapon : MonoBehaviour, IShootable
{
    public abstract void Shoot();

    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private Transform _firePoint;

    [SerializeField] private float _reloadTime = 1f;

    private InputService _inputService;
    private int _poolSize = 20;
    private Queue<Bullet> _bulletPool = new Queue<Bullet>();
    private float _fireTimer = 0f;
    private bool _isFiring = false;

    private void OnEnable()
    {
        if (_inputService == null) return;

        _inputService.Shoot += StartShoot;
        _inputService.StopShoot += StopShoot;
    }

    private void OnDisable()
    {
        if (_inputService == null) return;

        _inputService.Shoot -= StartShoot;
        _inputService.StopShoot -= StopShoot;
    }

    private void Start()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            Bullet bullet = Instantiate(_bulletPrefab);
            bullet.gameObject.SetActive(false);
            bullet.SetGun(this);
            _bulletPool.Enqueue(bullet);
        }
    }

    private void Update()
    {
        _fireTimer -= Time.deltaTime;

        if (_isFiring && _fireTimer <= 0f)
        {
            Fire();
            _fireTimer = _reloadTime;
        }

        if (Input.GetMouseButtonDown(0) && _fireTimer <= 0f)
        {
            Fire();
            _fireTimer = _reloadTime;
        }
    }

    public void Initialize(InputService inputService)
    {
        _inputService = inputService;
    }

    public void Fire()
    {
        if (_bulletPool.Count > 0)
        {
            Bullet bullet = _bulletPool.Dequeue();
            bullet.transform.position = _firePoint.position;
            bullet.transform.rotation = _firePoint.rotation;
            bullet.gameObject.SetActive(true);
        }
    }

    public void ReturnBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
        _bulletPool.Enqueue(bullet);
    }

    private void StartShoot() => _isFiring = true;

    private void StopShoot() => _isFiring = false;
}