using UnityEngine;

public class ClickSound : MonoBehaviour, IInteractable
{
    [SerializeField] private AudioClip audioClip;
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    
    public void Interact()
    {
        Debug.Log("Init");
        _audioSource.PlayOneShot(audioClip);
    }
}
