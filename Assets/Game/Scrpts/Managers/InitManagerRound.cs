using UnityEngine;
using UnityEngine.Animations;

public class InitManagerRound : MonoBehaviour
{
    [SerializeField] private PlayerController playerPrefab;
    [SerializeField] private Transform spawnPosition;
    [SerializeField] private Inventory inventory;
    private PlayerController _player;
    private void Awake()
    {
        Bootstrap();
    }
    
    public void Bootstrap()
    {
        if (FindAnyObjectByType<PlayerController>() == null)
        {
            _player = Instantiate(playerPrefab, spawnPosition.position, spawnPosition.rotation);
        }
        else
        {
            _player = FindAnyObjectByType<PlayerController>();
        }
        inventory.SetPlayer(_player.gameObject.GetComponent<ResourceManager>());
        _player.ZeroPosition(spawnPosition);
        _player.GetComponent<SnowGun>().SetRound(true);
        _player.FreezePlayer(false);
        BindSnowfall();
    }

    private void BindSnowfall()
    {
        GameObject snow = GameObject.Find("Snowfall");
        if (snow == null || !snow.TryGetComponent(out PositionConstraint constraint)) return;

        Transform playerCamera = _player.GetComponentInChildren<Camera>().transform;
        ConstraintSource source = new ConstraintSource { sourceTransform = playerCamera, weight = 1f };
        if (constraint.sourceCount == 0)
        {
            constraint.AddSource(source);
        }
        else
        {
            constraint.SetSource(0, source);
        }

        snow.transform.position = playerCamera.position + constraint.translationOffset;
        constraint.constraintActive = true;
    }
}
