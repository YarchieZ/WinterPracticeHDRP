using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoundFailure : MonoBehaviour
{
    [SerializeField] private CanvasGroup damageScreen;
    [SerializeField] private TMP_Text deathReason;
    [SerializeField] private AudioSource deathSound;
    [SerializeField] private int hitsToLose;
    private PlayerController _player;
    private int _hits;

    private void Start()
    {
        _player = FindAnyObjectByType<PlayerController>();
    }

    public void TakeHit()
    {
        if (_player.IsFrozen) return;

        _hits++;
        damageScreen.alpha += 1f / hitsToLose;
        if (_hits >= hitsToLose)
        {
            LoseRound();
            return;
        }

        StopAllCoroutines();
        StartCoroutine(FadeDamage());
    }

    private IEnumerator FadeDamage()
    {
        yield return new WaitForSeconds(15f);

        float speed = damageScreen.alpha / 2f;
        while (damageScreen.alpha > 0f)
        {
            damageScreen.alpha = Mathf.MoveTowards(damageScreen.alpha, 0f, speed * Time.deltaTime);
            yield return null;
        }
    }

    public void LoseRound()
    {
        if (_player.IsFrozen) return;

        _player.FreezePlayer(true);
        StopAllCoroutines();
        deathReason.text = _hits >= hitsToLose ? "Killed by a robot" : "You ran out of energy";
        deathReason.gameObject.SetActive(true);
        deathSound.Play();
        StartCoroutine(ReturnToBase());
    }

    private IEnumerator ReturnToBase()
    {
        GameObject playerUI = _player.GetComponentInChildren<SettingsMenu>().gameObject;
        playerUI.SetActive(false);

        while (damageScreen.alpha < 1f)
        {
            damageScreen.alpha = Mathf.MoveTowards(damageScreen.alpha, 1f, Time.deltaTime * 2f);
            yield return null;
        }

        yield return new WaitForSeconds(Mathf.Max(3f, deathSound.clip.length));
        playerUI.SetActive(true);
        SceneManager.LoadScene("MainBase");
    }
}
