public class WeaponSubstitute
{
    private int _currentIndex = 0;
    private Character _character;
    private InputService _inputService;
    private WeaponFactor _weaponFactor;

    public WeaponSubstitute(WeaponFactor weaponFactor, Character character, InputService inputService)
    {
        _weaponFactor = weaponFactor;
        _character = character;
        _inputService = inputService;

        SetWeapon(_currentIndex);
        _inputService.SwitchWeapon += SwitchWeapon;
    }

    private void SetWeapon(int index)
    {
        for (int i = 0; i < _weaponFactor.Weapons.Count; i++)
        {
            _weaponFactor.Weapons[i].gameObject.SetActive(i == index);
        }
        _character.SetWeapon(_weaponFactor.Weapons[index]);
    }

    public void SwitchWeapon()
    {
        _currentIndex = (_currentIndex + 1) % _weaponFactor.Weapons.Count;
        SetWeapon(_currentIndex);
    }

    public void Dispose()
    {
        _inputService.SwitchWeapon -= SwitchWeapon;
    }
}