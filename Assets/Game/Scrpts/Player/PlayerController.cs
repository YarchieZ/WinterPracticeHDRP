using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private LayerMask footstepLayerMask;
    [SerializeField] private AudioConfig[] audioConfigs;
    [SerializeField] private Transform overlapPos;
    [SerializeField] private Transform cam;
    [SerializeField] private float sensitivity;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float crouchSpeed;
    [SerializeField] private float crouchOffset;
    [SerializeField] private float gravity;
    [SerializeField] private float jumpHeight;
    [SerializeField] private float overlapRadius;
    [SerializeField] bool _blocker;
    private AudioSource _audioSource;
    private bool _isMoving;
    private CharacterController _controller;
    private float _verticalVelocity;
    private float _moveX;
    private float _moveY;
    private float _lookDirY;
    private float _lookDirX;
    private Vector3 _lookInput;
    private Vector3 _standingCameraPosition;

    public int SpeedLevel { get; private set; }
    public bool IsFrozen => _blocker;
    public bool IsCrouching { get; private set; }
    
    private void Awake()
    {
        Bootstrap();
    }
    private void Bootstrap()
    {
        
        DontDestroyOnLoad(gameObject);
        _audioSource = GetComponent<AudioSource>();
        _audioSource.mute = true;
        Cursor.lockState = CursorLockMode.Locked;
        _controller = GetComponent<CharacterController>();
        _standingCameraPosition = cam.localPosition;
        _lookDirY = cam.transform.eulerAngles.x;
        _lookDirX = cam.transform.eulerAngles.y;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.started && _controller.isGrounded)
        {
            _audioSource.mute = false;
        }
        else if (context.canceled)
        {
            _audioSource.mute = true;
        }
        /*else if (!_controller.isGrounded)
        {
            _audioSource.mute = true;
        }*/
        _moveX = context.ReadValue<Vector2>().x;
        _moveY = context.ReadValue<Vector2>().y;
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        _lookInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.performed || _blocker || !_controller.isGrounded) return;

        _verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.performed && !_blocker && Time.timeScale > 0f)
        {
            IsCrouching = true;
            cam.localPosition = _standingCameraPosition + Vector3.down * crouchOffset;
        }
        else if (context.canceled)
        {
            IsCrouching = false;
            cam.localPosition = _standingCameraPosition;
        }
    }

    private void FixedUpdate()
    {
        if (_blocker) return;
        ChangeClip();
    }

    private void Update()
    {
        if (_blocker) return;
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
        float speed = IsCrouching ? crouchSpeed : moveSpeed;
        moveVector *= speed * Time.deltaTime;
        if (_controller.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }
        _verticalVelocity -= gravity * Time.deltaTime;
        moveVector.y = _verticalVelocity * Time.deltaTime;
        _controller.Move(moveVector);
    }

    private void ChangeClip()
    {
        var colliders = Physics.OverlapSphere(overlapPos.position, overlapRadius, footstepLayerMask);
        if (colliders.Length > 0)
        {
            foreach (var audioConfig in audioConfigs)
            {
                if (LayerMaskUtil.ContainsLayer(audioConfig.layerMask, colliders[0].gameObject))
                {
                    if (_audioSource.clip == audioConfig.footsteps) return;
                    _audioSource.clip = audioConfig.footsteps;
                    _audioSource.Play();
                    break;
                }
            }
        }
    }
    public void UpgradeSpeed(float amount)
    {
        if (SpeedLevel >= 3) return;

        moveSpeed += amount;
        SpeedLevel++;
    }

    public void FreezePlayer(bool freeze)
    {
        _blocker = freeze;
    }
    
    public void ZeroPosition(Transform ZeroPos)
    {
        _moveX = 0;
        _moveY = 0;
        _verticalVelocity = 0f;
        transform.position = ZeroPos.position;
        Physics.SyncTransforms();
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(overlapPos.position, overlapRadius);
    }
}


[Serializable]
public class AudioConfig
{
    public  AudioClip footsteps;
    public LayerMask layerMask;
}
