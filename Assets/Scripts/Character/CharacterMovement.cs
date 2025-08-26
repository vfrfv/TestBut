using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _rotateSpeed = 720f;

    private Transform _cameraTransform;
    private CharacterController _controller;
    private Vector3 _inputDirection;
    private InputService _inputService;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();

        if (_cameraTransform == null && Camera.main != null)
            _cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        _inputDirection = Vector3.ClampMagnitude(_inputService.InputDirection, 1f);

        float dt = Time.deltaTime;
        Move(dt);
        Rotate(dt);
    }

    public void Initialize(InputService inputService)
    {
        _inputService = inputService;
    }

    private void Move(float dt)
    {
        if (_inputDirection.sqrMagnitude < 0.001f)
            return;

        Vector3 move = transform.right * _inputDirection.x +
                       transform.forward * _inputDirection.z;

        _controller.Move(move * (_moveSpeed * dt));
    }

    private void Rotate(float dt)
    {
        if (_cameraTransform == null) return;

        Vector3 forward = _cameraTransform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(forward.normalized);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotateSpeed * dt);
    }
}