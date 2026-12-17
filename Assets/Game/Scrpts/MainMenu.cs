using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup buttons;
    [SerializeField] private GameObject controls;
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private float fadeTime;
    [SerializeField] private string sceneName;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (controls.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ShowControls(false);
        }
    }

    public void ShowControls(bool show)
    {
        buttons.gameObject.SetActive(!show);
        controls.SetActive(show);
    }

    public void StartGame()
    {
        if (blackScreen.gameObject.activeSelf) return;

        blackScreen.gameObject.SetActive(true);
        buttons.interactable = false;
        StartCoroutine(FadeOut());
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator FadeOut()
    {
        while (blackScreen.alpha < 1f)
        {
            blackScreen.alpha = Mathf.MoveTowards(blackScreen.alpha, 1f, Time.unscaledDeltaTime / fadeTime);
            yield return null;
        }

        yield return SceneManager.LoadSceneAsync(sceneName);
    }
}
