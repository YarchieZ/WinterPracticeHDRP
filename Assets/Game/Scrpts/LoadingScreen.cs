using System.Collections;
using System.Threading;
using UnityEngine;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private bool fadeIn;
    [SerializeField] private float fadeTime;
    private float _timer;

    private void Start()
    {
        StartCoroutine(FadeIn());
    }
    public IEnumerator FadeIn()
    {
        yield return  new WaitForSeconds(1f);
        while (_timer <= fadeTime)
        {
            canvasGroup.alpha = 1f - Mathf.Lerp(0, 1, _timer / fadeTime);
            _timer += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 0f;
    }
}
