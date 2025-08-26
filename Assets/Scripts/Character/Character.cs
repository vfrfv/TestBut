using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(CharacterMovement))]
public class Character : MonoBehaviour
{
    [SerializeField] private Transform _weaponPoint;
    [SerializeField] private CharacterMovement _characterMovement;
    [SerializeField] private Health _health;

    private IShootable _currentWeapon;

    public Transform WeaponPoint => _weaponPoint;
    public CharacterMovement Movement => _characterMovement;
    public Health Health => _health;

    public void SetWeapon<T>(T weapon) where T : IShootable
    {
        _currentWeapon = weapon;
    }
}