using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private float sensitivity;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float gravity;
    private CharacterController _controller;
    private float _moveX;
    private float _moveY;
    private float _lookDirY;
    private float _lookDirX;
    private Vector3 _lookInput;
    
    private void Awake()
    {
        Bootstrap();
    }
    private void Bootstrap()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _controller = GetComponent<CharacterController>();
        _lookDirY = cam.transform.eulerAngles.x;
        _lookDirX = cam.transform.eulerAngles.y;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _moveX = context.ReadValue<Vector2>().x;
        _moveY = context.ReadValue<Vector2>().y;
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        _lookInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        Move();
        Look();
    }

    private void Look()
    {
        _lookDirY += _lookInput.x * sensitivity * Time.deltaTime;
        _lookDirX += _lookInput.y * sensitivity * Time.deltaTime * -1;
        _lookDirX = Mathf.Clamp(_lookDirX, -90f, 90f);
        transform.rotation = Quaternion.Euler(0, _lookDirY, 0);
        cam.localRotation = Quaternion.Euler(_lookDirX, 0, 0);
        
    }

    private void Move()
    {
        Vector3 moveVector = new Vector3(_moveX, 0, _moveY);
        moveVector = transform.TransformDirection(moveVector);
        moveVector *= moveSpeed * Time.deltaTime;
        moveVector -= new Vector3(0, gravity * Time.deltaTime, 0);
        _controller.Move(moveVector);
    }
}
