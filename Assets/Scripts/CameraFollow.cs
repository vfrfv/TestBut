using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float _distance = 5f;
    [SerializeField] private float _height = 2f;
    [SerializeField] private float _rotationSpeed = 3f;

     private Transform _target;

    private float _yaw;
    private float _pitch;

    public void SetTarget(Transform target) => _target = target;

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;
        _yaw = angles.y;
        _pitch = angles.x;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (_target == null) return;

        _yaw += Input.GetAxis("Mouse X") * _rotationSpeed;
        _pitch -= Input.GetAxis("Mouse Y") * _rotationSpeed;
        _pitch = Mathf.Clamp(_pitch, -20f, 60f);

        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -_distance);

        Vector3 targetPosition = _target.position + Vector3.up * _height + offset;
        transform.position = targetPosition;

        transform.LookAt(_target.position + Vector3.up * _height);
    }
}