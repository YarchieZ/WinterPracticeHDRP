using UnityEngine;

public class InitManagerBase : MonoBehaviour
{
    private PlayerController _player;
    private void Awake()
    {
        _player = FindAnyObjectByType<PlayerController>();
        _player.ZeroPosition();
        _player.FreezePlayer(false);
    }
}
