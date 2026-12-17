using UnityEngine;
using UnityEngine.InputSystem;

public class SnowGun : MonoBehaviour
{
    [SerializeField] private GameObject gun;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Snowball snowballPrefab;
    [SerializeField] private float shotSpeed;

    private PlayerController _player;
    private Collider[] _playerColliders;
    private int _remaining;
    private bool _inRound;

    public int Capacity { get; private set; }
    public int NextCapacity => Capacity == 0 ? 5 : Mathf.Min(Capacity + 3, 100);

    private void Awake()
    {
        _player = GetComponent<PlayerController>();
        _playerColliders = GetComponents<Collider>();
    }

    public void Upgrade()
    {
        Capacity = NextCapacity;
        gun.SetActive(true);
    }

    public void SetVisible(bool visible)
    {
        gun.SetActive(visible && Capacity > 0);
    }

    public void SetRound(bool inRound)
    {
        _inRound = inRound;
        _remaining = inRound ? Capacity : 0;
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed || !_inRound || Capacity == 0 || _player.IsFrozen || Time.timeScale == 0f) return;

        if (_remaining == 0)
        {
            GetComponent<PlayerTooltip>().Show("Out of ammo");
            return;
        }

        Snowball snowball = Instantiate(snowballPrefab, firePoint.position, firePoint.rotation);
        snowball.Launch(shotSpeed, _playerColliders);
        _remaining--;
    }
}
