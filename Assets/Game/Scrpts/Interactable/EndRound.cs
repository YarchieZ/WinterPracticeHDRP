using System.Collections;
using System.Numerics;
using UnityEngine;
using UnityEngine.SceneManagement;
using Vector3 = UnityEngine.Vector3;

public class EndRound : MonoBehaviour, IInteractable
{
    [SerializeField] Transform ZeroPoss;
    [SerializeField] private string sceneName;
    [SerializeField] private float fadeOutTime;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private Inventory inventory;
    [SerializeField] private bool saveInv;
    private bool _alreadyPressed;
    private float _timer;
    private PlayerController player;
    public void Interact(GameObject interactor)
    {
        player = interactor.GetComponent<PlayerController>();
        if (_alreadyPressed || player.IsFrozen)
        {
            return;
        }
        _alreadyPressed = true;
        player.FreezePlayer(true);
        StartCoroutine(FadeOut());
        if (saveInv)
        {
            inventory.SaveRoundInfo();   
        }
    }
    
    private IEnumerator FadeOut()
    {
        while (_timer <= fadeOutTime)
        {
            canvasGroup.alpha = Mathf.Lerp(0, 1, _timer / fadeOutTime);
            _timer += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = 1;
        audioSource.PlayOneShot(audioClip);
        player.ZeroPosition(ZeroPoss);
        yield return new WaitForSeconds(3.5f);
        SceneManager.LoadScene(sceneName);
    }
}
