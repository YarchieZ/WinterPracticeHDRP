using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerPresents : MonoBehaviour
{
    [SerializeField] private Transform hand;
    [SerializeField] private TMP_Text counter;
    [SerializeField] private float roundCounterScale;
    [SerializeField] private int goal;
    private readonly HashSet<Present> _delivered = new HashSet<Present>();
    private PlayerTooltip _tooltip;
    private SnowGun _gun;
    private int _count;

    public Present Pending { get; private set; }
    public Present Held { get; private set; }

    private void Awake()
    {
        _tooltip = GetComponent<PlayerTooltip>();
        _gun = GetComponent<SnowGun>();
        SetCounterScale(SceneManager.GetActiveScene());
        UpdateCounter();
        SceneManager.activeSceneChanged += ChangeScene;
    }

    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= ChangeScene;
    }

    private void ChangeScene(Scene previous, Scene next)
    {
        SetCounterScale(next);
        if (Held == null) return;

        Destroy(Held.gameObject);
        Release();
    }

    private void SetCounterScale(Scene scene)
    {
        counter.rectTransform.localScale = scene.name == "SampleScene" ? Vector3.one * roundCounterScale : Vector3.one;
    }

    public bool Delivered(Present prefab)
    {
        return _delivered.Contains(prefab);
    }

    public bool CanMake(Present prefab, int types)
    {
        if (Pending != null || _count >= goal) return false;

        int remaining = goal - _count;
        int missingTypes = types - _delivered.Count;
        return !Delivered(prefab) || remaining > missingTypes;
    }

    public void Craft(Present prefab, Transform spawn)
    {
        Pending = prefab;
        Spawn(spawn);
    }

    public void Spawn(Transform spawn)
    {
        if (Pending == null) return;

        Present present = Instantiate(Pending, spawn.position, spawn.rotation);
        present.transform.position += Vector3.up * present.GetComponent<BoxCollider>().size.y * 0.5f;
    }

    public void Take(Present present)
    {
        if (Held != null || Pending == null || GetComponent<PlayerController>().IsFrozen) return;

        Held = present;
        present.GetComponent<Collider>().enabled = false;
        present.transform.SetParent(hand, false);
        present.transform.localPosition = Vector3.zero;
        present.transform.localRotation = Quaternion.identity;
        _gun.SetVisible(false);
        _tooltip.SetHint("Bring the present to the tube");
    }

    public void Release()
    {
        Held = null;
        _gun.SetVisible(true);
        _tooltip.SetHint("");
    }

    public void Deliver()
    {
        _delivered.Add(Pending);
        Pending = null;
        _count++;
        UpdateCounter();
    }

    private void UpdateCounter()
    {
        counter.text = $"PRESENTS  {_count} / {goal}";
    }
}
