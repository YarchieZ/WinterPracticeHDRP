using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private Renderer lights;
    [SerializeField] private float shrinkTime;
    [SerializeField] private float slowInterval;
    [SerializeField] private float fastInterval;
    private int _hits;

    public bool TakeHit()
    {
        if (_hits >= 3) return true;

        CancelInvoke(nameof(Blink));
        _hits++;
        if (_hits == 3)
        {
            StartCoroutine(Shrink());
            return true;
        }

        float interval = _hits == 1 ? slowInterval : fastInterval;
        Blink();
        InvokeRepeating(nameof(Blink), interval, interval);
        return false;
    }

    private IEnumerator Shrink()
    {
        GetComponent<Enemy>().enabled = false;
        GetComponent<NavMeshAgent>().enabled = false;
        Collider body = GetComponentInChildren<Collider>();
        Vector3 center = body.bounds.center;
        body.enabled = false;

        Vector3 position = transform.position;
        Vector3 scale = transform.localScale;
        float timer = 0f;
        while (timer < shrinkTime)
        {
            timer += Time.deltaTime;
            transform.position = Vector3.Lerp(position, center, timer / shrinkTime);
            transform.localScale = Vector3.Lerp(scale, Vector3.zero, timer / shrinkTime);
            yield return null;
        }

        Destroy(gameObject);
    }

    private void Blink()
    {
        lights.enabled = !lights.enabled;
    }
}
