using UnityEngine;

public class InitManagerRound : MonoBehaviour
{
    private PlayerController _player;
    private void Awake()
    {
        _player = FindAnyObjectByType<PlayerController>();
        _player.ZeroPosition();
        _player.FreezePlayer(false);
        
    }
}
