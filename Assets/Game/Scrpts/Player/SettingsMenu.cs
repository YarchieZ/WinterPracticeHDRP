using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject menuButtons;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private UnityEngine.UI.Button resumeButton;
    [SerializeField] private TextMeshProUGUI volumeText;
    [SerializeField] private TextMeshProUGUI sensitivityText;
    private InputActionMap _playerActions;
    private float _timeScale;

    private void Awake()
    {
        if (menuButtons == null)
        {
            _playerActions = GetComponentInParent<PlayerInput>().actions.FindActionMap("Player");
        }

        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 100f);
        sensitivitySlider.value = PlayerPrefs.GetFloat("MouseSensitivity", 100f);
        SetVolume(volumeSlider.value);
        SetSensitivity(sensitivitySlider.value);
        volumeSlider.onValueChanged.AddListener(SetVolume);
        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        resumeButton.onClick.AddListener(Resume);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (panel.activeSelf)
        {
            Resume();
        }
        else if (menuButtons == null)
        {
            SetPause(true);
        }
    }

    public void OpenSettings()
    {
        menuButtons.SetActive(false);
        panel.SetActive(true);
    }

    private void Resume()
    {
        SaveSettings();
        if (menuButtons != null)
        {
            panel.SetActive(false);
            menuButtons.SetActive(true);
            return;
        }

        SetPause(false);
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetFloat("Volume", volumeSlider.value);
        PlayerPrefs.SetFloat("MouseSensitivity", sensitivitySlider.value);
        PlayerPrefs.Save();
    }

    public void ReturnToMenu()
    {
        Resume();
        SceneManager.MoveGameObjectToScene(transform.root.gameObject, SceneManager.GetActiveScene());
        SceneManager.LoadScene("Main Menu");
    }

    private void SetPause(bool pause)
    {
        if (pause)
        {
            _timeScale = Time.timeScale;
            Time.timeScale = 0f;
            _playerActions.Disable();
        }
        else
        {
            Time.timeScale = _timeScale;
            _playerActions.Enable();
        }

        AudioListener.pause = pause;
        Cursor.lockState = pause ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = pause;
        panel.SetActive(pause);
    }

    private void SetVolume(float value)
    {
        AudioListener.volume = value / 100f;
        volumeText.text = value + "%";
    }

    private void SetSensitivity(float value)
    {
        sensitivityText.text = value + "%";
        if (menuButtons != null) return;

        float scale = value / 100f;
        _playerActions["Look"].ApplyBindingOverride(new InputBinding
        {
            path = "<Pointer>/delta",
            overrideProcessors = System.FormattableString.Invariant($"scaleVector2(x={scale},y={scale})")
        });
    }

    private void OnDisable()
    {
        if (panel != null && panel.activeSelf)
        {
            Resume();
        }
    }
}
