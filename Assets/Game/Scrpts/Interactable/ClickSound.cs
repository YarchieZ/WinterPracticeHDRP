using UnityEngine;

public class ClickSound : MonoBehaviour, IInteractable
{
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private bool createSource;
    [SerializeField] private float destroyTimer;
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    
    public void Interact(GameObject interactor)
    {
        if (createSource)
        {
            GameObject newObj = Instantiate(new GameObject(), transform.position, transform.rotation);
            AudioSource newSource = newObj.AddComponent<AudioSource>();
            newSource.PlayOneShot(audioClip);
            Destroy(newObj, destroyTimer);
        }
        else
        {
            _audioSource.PlayOneShot(audioClip);
        }
        
    }
}
