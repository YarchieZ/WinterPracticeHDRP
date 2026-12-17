using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Workbench : MonoBehaviour, IInteractable
{
    [Serializable]
    private class Recipe
    {
        [SerializeField] private Present prefab;
        [SerializeField] private Sprite icon;
        [SerializeField] private int organics;
        [SerializeField] private int metals;
        [SerializeField] private int plastics;
        private PresentRow _row;

        public void Setup(Workbench bench)
        {
            _row = Instantiate(bench.row, bench.row.transform.parent);
            _row.Setup(prefab.name, icon, () => Craft(bench));
        }

        private bool HasResources(ResourceManager resources)
        {
            return resources.Organics >= organics && resources.Metals >= metals && resources.Plastics >= plastics;
        }

        private void Craft(Workbench bench)
        {
            if (!bench._isOpen || !HasResources(bench._resources)) return;
            if (!bench._presents.CanMake(prefab, bench.recipes.Length)) return;

            bench._presents.Craft(prefab, bench.giftSpawn);
            bench.craftSource.PlayOneShot(bench.craftSounds[UnityEngine.Random.Range(0, bench.craftSounds.Length)]);
            bench._resources.RemoveResource(ResourceType.Organics, organics);
            bench._resources.RemoveResource(ResourceType.Metals, metals);
            bench._resources.RemoveResource(ResourceType.Plastics, plastics);
            bench.Close();
        }

        public void Refresh(Workbench bench)
        {
            _row.ShowCosts(bench._resources, organics, metals, plastics);
            bool allowed = bench._presents.CanMake(prefab, bench.recipes.Length);
            _row.SetState(bench._presents.Delivered(prefab), allowed, HasResources(bench._resources));
        }
    }

    [SerializeField] private Transform giftSpawn;
    [SerializeField] private AudioSource craftSource;
    [SerializeField] private AudioClip[] craftSounds;
    [SerializeField] private Recipe[] recipes;
    [SerializeField] private PresentRow row;
    [SerializeField] private GameObject menu;
    [SerializeField] private Button closeButton;
    [SerializeField] private TMP_Text organicsCount;
    [SerializeField] private TMP_Text metalsCount;
    [SerializeField] private TMP_Text plasticsCount;
    private PlayerPresents _presents;
    private ResourceManager _resources;
    private PlayerController _player;
    private InteractionManager _interaction;
    private SettingsMenu _settings;
    private CursorLockMode _previousLock;
    private bool _previousVisibility;
    private bool _isOpen;

    private void Start()
    {
        _player = FindAnyObjectByType<PlayerController>();
        _presents = _player.GetComponent<PlayerPresents>();
        _resources = _player.GetComponent<ResourceManager>();
        _interaction = _player.GetComponent<InteractionManager>();
        _settings = _player.GetComponentInChildren<SettingsMenu>();
        _presents.Spawn(giftSpawn);

        closeButton.onClick.AddListener(Close);
        foreach (Recipe recipe in recipes)
        {
            recipe.Setup(this);
        }
    }

    public void Interact(GameObject interactor)
    {
        if (_isOpen || _player.IsFrozen || Time.timeScale == 0f) return;

        if (_presents.Pending != null)
        {
            if (_presents.Held == null)
            {
                _player.GetComponent<PlayerTooltip>().Show("Pick up the present on the workbench");
            }
            return;
        }

        _isOpen = true;
        _previousLock = Cursor.lockState;
        _previousVisibility = Cursor.visible;
        _player.FreezePlayer(true);
        _interaction.enabled = false;
        _settings.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Refresh();
        menu.SetActive(true);
    }

    private void Refresh()
    {
        organicsCount.text = _resources.Organics.ToString();
        metalsCount.text = _resources.Metals.ToString();
        plasticsCount.text = _resources.Plastics.ToString();
        foreach (Recipe recipe in recipes)
        {
            recipe.Refresh(this);
        }
    }

    private void LateUpdate()
    {
        if (_isOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    private void Close()
    {
        if (!_isOpen)
        {
            return;
        }

        _isOpen = false;
        if (menu != null)
        {
            menu.SetActive(false);
        }
        if (_player != null)
        {
            _player.FreezePlayer(false);
            _interaction.enabled = true;
            if (_settings != null)
            {
                _settings.enabled = true;
            }
        }
        Cursor.lockState = _previousLock;
        Cursor.visible = _previousVisibility;
    }

    private void OnDisable()
    {
        Close();
    }
}
