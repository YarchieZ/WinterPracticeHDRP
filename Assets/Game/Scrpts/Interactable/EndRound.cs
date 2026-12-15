using System.Collections;
using System.Numerics;
using UnityEngine;
using UnityEngine.SceneManagement;
using Vector3 = UnityEngine.Vector3;

public class EndRound : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayerController player;
    [SerializeField] private string sceneName;
    [SerializeField] private float fadeOutTime;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;
    private float _timer;
    public void Interact()
    {
        player.FreezePlayer(true);
        StartCoroutine(FadeOut());
    }

    private void SaveRoundInfo()
    {
        canvasGroup.alpha = 0;
    }
    private IEnumerator FadeOut()
    {
        while (_timer <= fadeOutTime)
        {
            canvasGroup.alpha = Mathf.Lerp(0, 1, _timer / fadeOutTime);
            _timer += Time.deltaTime;
            yield return null;
        }
        audioSource.PlayOneShot(audioClip);
        player.ZeroPosition();
        yield return new WaitForSeconds(3.5f);
        SceneManager.LoadScene(sceneName);
    }
}
