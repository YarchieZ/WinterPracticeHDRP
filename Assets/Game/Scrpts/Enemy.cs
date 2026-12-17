using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private Snowball snowballPrefab;
    [SerializeField] private float patrolRadius;
    [SerializeField] private float detectionRadius;
    [SerializeField] private float attackDistance;
    [SerializeField] private float shotInterval;
    [SerializeField] private float shotSpeed;
    [SerializeField] private AudioSource voice;
    [SerializeField] private AudioClip passiveSound;
    [SerializeField] private AudioClip aggressiveSound;
    private NavMeshAgent _agent;
    private PlayerController _player;
    private RoundFailure _roundFailure;
    private Collider[] _colliders;
    private int _sightMask;
    private float _nextShot;
    private float _nextPath;
    private float _nextVoice;
    private bool _chasing;

    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _player = FindAnyObjectByType<PlayerController>();
        _roundFailure = FindAnyObjectByType<RoundFailure>();
        _colliders = GetComponentsInChildren<Collider>();
        _sightMask = ~LayerMask.GetMask("Enemy");
        _nextVoice = Time.time + Random.Range(2f, 6f);
    }

    private void Update()
    {
        if (Time.timeScale == 0f || !_agent.isOnNavMesh) return;
        if (_player.IsFrozen)
        {
            _agent.isStopped = true;
            return;
        }

        Vector3 direction = _player.transform.position - transform.position;
        direction.y = 0f;
        float distance = direction.magnitude;
        bool seesPlayer = CanSeePlayer(direction, distance);
        bool canShoot = seesPlayer && distance <= attackDistance;
        UpdateVoice(seesPlayer);

        _agent.isStopped = canShoot;
        _agent.updateRotation = !canShoot;
        if (canShoot)
        {
            Shoot(direction);
            return;
        }

        if (Time.time < _nextPath) return;
        _nextPath = Time.time + 0.2f;
        if (seesPlayer)
        {
            _chasing = true;
            _agent.SetDestination(_player.transform.position);
        }
        else if (_chasing || !_agent.pathPending && (!_agent.hasPath || _agent.remainingDistance < 0.4f))
        {
            if (_chasing) _agent.ResetPath();
            _chasing = false;
            Patrol();
        }
    }

    private void UpdateVoice(bool seesPlayer)
    {
        bool spottedPlayer = seesPlayer && voice.clip != aggressiveSound;
        if (!spottedPlayer && (Time.time < _nextVoice || voice.isPlaying)) return;

        voice.clip = seesPlayer ? aggressiveSound : passiveSound;
        voice.Play();
        float delay = seesPlayer ? Random.Range(2f, 5f) : Random.Range(6f, 12f);
        _nextVoice = Time.time + voice.clip.length + delay;
    }

    private bool CanSeePlayer(Vector3 direction, float distance)
    {
        float facing = Vector3.Dot(transform.forward, direction.normalized);
        if (facing < 0.5f) return false;

        float radius = detectionRadius * 2f * facing;
        if (_player.IsCrouching) radius *= 0.5f;
        if (distance > radius) return false;

        return Physics.Linecast(transform.position + Vector3.up, _player.transform.position,
            out RaycastHit hit, _sightMask, QueryTriggerInteraction.Ignore) && hit.transform == _player.transform;
    }

    private void Patrol()
    {
        Vector2 offset = Random.insideUnitCircle * patrolRadius;
        Vector3 point = transform.position + new Vector3(offset.x, 0f, offset.y);
        if (NavMesh.SamplePosition(point, out NavMeshHit hit, 2f, _agent.areaMask))
        {
            _agent.SetDestination(hit.position);
        }
    }

    private void Shoot(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(direction);
        if (Time.time < _nextShot) return;

        _nextShot = Time.time + shotInterval;
        Quaternion aim = Quaternion.LookRotation(_player.transform.position - firePoint.position);
        Snowball snowball = Instantiate(snowballPrefab, firePoint.position, aim);
        snowball.Launch(shotSpeed, _colliders, _roundFailure);
    }
}
