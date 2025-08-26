using System.Collections.Generic;
using UnityEngine;

public class WeaponFactor
{
    private List<Weapon> _weapons = new List<Weapon>();
    private Character _character;

    public List<Weapon> Weapons => _weapons;

    public WeaponFactor(List<Weapon> weaponPrefabs, Character character, InputService inputService)
    {
        _character = character;

        foreach (var prefab in weaponPrefabs)
        {
            Weapon weapon = Object.Instantiate(prefab, _character.WeaponPoint.transform.position, Quaternion.identity);
            weapon.gameObject.SetActive(false);
            weapon.Initialize(inputService);
            weapon.transform.SetParent(_character.WeaponPoint.transform);

            _weapons.Add(weapon);
        }
    }
}