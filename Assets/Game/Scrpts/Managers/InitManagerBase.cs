using UnityEngine;

public class InitManagerBase : MonoBehaviour
{
    [SerializeField] private PlayerController playerPrefab;
    [SerializeField] private Transform playerSpawn;
    private PlayerController _player;
    private void Awake()
    {
        Bootstrap();
    }

    public void Bootstrap()
    {
        _player = FindAnyObjectByType<PlayerController>();
        if (_player == null)
        {
            _player = Instantiate(playerPrefab, playerSpawn.position, playerSpawn.rotation);
        }

        _player.ZeroPosition(playerSpawn);
        _player.GetComponent<SnowGun>().SetRound(false);
        _player.FreezePlayer(false);
    }
}
