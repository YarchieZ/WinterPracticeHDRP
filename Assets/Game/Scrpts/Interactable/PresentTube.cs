using UnityEngine;

public class PresentTube : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform lid;
    [SerializeField] private Transform opening;
    [SerializeField] private float openAngle;
    [SerializeField] private float openDistance;
    private PlayerPresents _player;
    private Quaternion _closed;
    private float _progress;
    private bool _finishOpening;

    private void Start()
    {
        _player = FindAnyObjectByType<PlayerPresents>();
        _closed = lid.localRotation;
    }

    private void Update()
    {
        bool near = _player.Held != null && Vector3.Distance(_player.transform.position, opening.position) < openDistance;
        _progress = Mathf.MoveTowards(_progress, near || _finishOpening ? 1f : 0f, Time.deltaTime * 2.5f);
        if (_progress >= 1f) _finishOpening = false;

        float angle = Mathf.SmoothStep(0f, openAngle, _progress);
        lid.localRotation = Quaternion.AngleAxis(angle, Vector3.forward) * _closed;
    }

    public void Interact(GameObject interactor)
    {
        if (_player.Held == null || interactor.GetComponent<PlayerController>().IsFrozen) return;

        _finishOpening = true;
        Destroy(_player.Held.gameObject);
        _player.Release();
        _player.Deliver();
    }
}
