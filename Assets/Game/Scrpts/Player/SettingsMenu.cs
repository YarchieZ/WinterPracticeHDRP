using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private UnityEngine.UI.Button resumeButton;
    [SerializeField] private TextMeshProUGUI volumeText;
    [SerializeField] private TextMeshProUGUI sensitivityText;
    private InputActionMap _playerActions;
    private float _timeScale;

    private void Awake()
    {
        _playerActions = GetComponentInParent<PlayerInput>().actions.FindActionMap("Player");
        volumeSlider.value = AudioListener.volume * 100f;
        volumeText.text = volumeSlider.value + "%";
        sensitivityText.text = sensitivitySlider.value + "%";
        volumeSlider.onValueChanged.AddListener(SetVolume);
        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        resumeButton.onClick.AddListener(Resume);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetPause(!panel.activeSelf);
        }
    }

    private void Resume()
    {
        SetPause(false);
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
        float scale = value / 100f;
        _playerActions["Look"].ApplyBindingOverride(new InputBinding
        {
            path = "<Pointer>/delta",
            overrideProcessors = System.FormattableString.Invariant($"scaleVector2(x={scale},y={scale})")
        });
        sensitivityText.text = value + "%";
    }

    private void OnDisable()
    {
        if (panel != null && panel.activeSelf)
        {
            SetPause(false);
        }
    }
}
