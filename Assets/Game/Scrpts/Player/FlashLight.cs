using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class FlashLight : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tooltipText;
    [SerializeField] private GameObject flashLight;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip off;
    [SerializeField] private AudioClip on;
    [SerializeField] private float minTimeUntilBroken;
    [SerializeField] private float maxTimeUntilBroken;
    private bool _isFixed;
    private bool _isBroken;

    public bool IsFixed
    {
        get
        {
            return _isFixed;
        }
    }

    public void FixFlashLight()
    {
        _isFixed = true;
    }
    public void OnFlashlightClicked(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (_isBroken)
            {
                StopCoroutine(FlashlightTooltip());
                audioSource.PlayOneShot(on);
                tooltipText.text = "Flashlight is broken";
                StartCoroutine(FlashlightTooltip());
                return;
            }
            StopCoroutine(BrokenFlashlight());
            if (flashLight.activeInHierarchy)
            {
                audioSource.PlayOneShot(off);
            }
            else
            {
                audioSource.PlayOneShot(on);
            }
            flashLight.SetActive(!flashLight.activeInHierarchy);
            if (_isFixed == false)
            {
                StartCoroutine(BrokenFlashlight());
            }   
        }
    }

    private IEnumerator BrokenFlashlight()
    {
        yield return new WaitForSeconds(Random.Range(minTimeUntilBroken, maxTimeUntilBroken));
        _isBroken = true;
        audioSource.PlayOneShot(off);
        flashLight.SetActive(false);
        StartCoroutine(FlashlightReset());
    }

    private IEnumerator FlashlightReset()
    {
        yield return new WaitForSeconds(Random.Range(10f, 15f));
        _isBroken = false;
    }

    private IEnumerator FlashlightTooltip()
    {
        yield return new WaitForSeconds(2f);
        tooltipText.text = "";
    }
}
