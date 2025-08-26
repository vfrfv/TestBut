using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int _maxHealth = 100;

    private int _currentHealth;

    public event Action Died;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;

        if (_currentHealth < 0)
            _currentHealth = 0;


        if (_currentHealth == 0)
            Die();
    }

    private void Die()
    {
        gameObject.SetActive(false);
        Died?.Invoke();
    }
}