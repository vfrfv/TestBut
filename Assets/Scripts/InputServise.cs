using System;
using UnityEngine;

public class InputService
{
    private Vector3 _inputDirection;

    public Vector3 InputDirection => _inputDirection;

    public event Action Shoot;
    public event Action StopShoot;
    public event Action SwitchWeapon;

    public void TrackClicks()
    {
        if (Input.GetMouseButtonDown(0))
            Shoot?.Invoke();

        else if (Input.GetMouseButtonUp(0))
            StopShoot?.Invoke();

        else if (Input.GetKeyDown(KeyCode.Space))
            SwitchWeapon?.Invoke();

        Move();
    }

    private void Move()
    {
        _inputDirection = new Vector3(
          Input.GetAxisRaw("Horizontal"),
          0,
          Input.GetAxisRaw("Vertical")
      );
    }
}