using UnityEngine;

public class Snowball : MonoBehaviour
{
    [SerializeField] private ParticleSystem burst;
    [SerializeField] private AudioClip[] throwSounds;
    [SerializeField] private AudioClip[] hitSounds;
    [SerializeField] private float throwVolume = 12f;
    [SerializeField] private float playerHitVolume = 5f;

    private RoundFailure _roundFailure;

    public void Launch(float speed, Collider[] ownerColliders, RoundFailure roundFailure = null)
    {
        PlaySound(throwSounds, throwVolume);
        _roundFailure = roundFailure;
        SphereCollider sphere = GetComponent<SphereCollider>();
        foreach (Collider ownerCollider in ownerColliders)
        {
            Physics.IgnoreCollision(sphere, ownerCollider);
        }

        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
        Destroy(gameObject, 6f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (burst == null) return;

        if (_roundFailure == null)
        {
            EnemyHealth enemy = collision.gameObject.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                PlaySound(hitSounds, 1f);
                if (enemy.TakeHit())
                {
                    burst = null;
                    Destroy(gameObject);
                    return;
                }
            }
        }
        else if (collision.gameObject.TryGetComponent<PlayerController>(out _))
        {
            PlaySound(hitSounds, playerHitVolume);
            _roundFailure.TakeHit();
        }

        burst.transform.SetParent(null, true);
        burst.Play();
        burst = null;
        Destroy(gameObject);
    }

    private void PlaySound(AudioClip[] sounds, float volume)
    {
        AudioClip clip = sounds[Random.Range(0, sounds.Length)];
        AudioSource source = new GameObject("Snowball Sound").AddComponent<AudioSource>();
        source.transform.position = transform.position;
        source.spatialBlend = 1f;
        source.PlayOneShot(clip, volume);
        Destroy(source.gameObject, clip.length);
    }
}
