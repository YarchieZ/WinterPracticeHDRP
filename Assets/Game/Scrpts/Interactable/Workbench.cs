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
        public GameObject prefab;
        public int organics;
        public int metals;
        public int plastics;

        public bool CanCraft(ResourceManager resources)
        {
            return prefab != null && organics >= 0 && metals >= 0 && plastics >= 0 &&
                   resources.Organics >= organics && resources.Metals >= metals && resources.Plastics >= plastics;
        }
    }

    [Serializable]
    private class RecipeRow
    {
        public TMP_Text organics;
        public TMP_Text metals;
        public TMP_Text plastics;
        public Button craftButton;
        public TMP_Text buttonLabel;

        public void Refresh(Recipe recipe, ResourceManager resources)
        {
            ShowCost(organics, recipe.organics, resources.Organics);
            ShowCost(metals, recipe.metals, resources.Metals);
            ShowCost(plastics, recipe.plastics, resources.Plastics);
            craftButton.interactable = recipe.CanCraft(resources);
            buttonLabel.text = craftButton.interactable ? "CRAFT" : "NEED MORE";
            if (recipe.prefab == null)
            {
                buttonLabel.text = "UNAVAILABLE";
            }
            buttonLabel.color = craftButton.interactable ? Color.white : new Color32(218, 204, 185, 255);
        }

        private void ShowCost(TMP_Text label, int cost, int available)
        {
            label.text = cost.ToString();
            label.color = available >= cost ? Color.white : new Color32(255, 135, 120, 255);
        }
    }

    [SerializeField] private Transform giftSpawn;
    [SerializeField] private Recipe smallGift;
    [SerializeField] private Recipe mediumGift;
    [SerializeField] private Recipe largeGift;
    [SerializeField] private GameObject menu;
    [SerializeField] private Button closeButton;
    [SerializeField] private TMP_Text organicsCount;
    [SerializeField] private TMP_Text metalsCount;
    [SerializeField] private TMP_Text plasticsCount;
    [SerializeField] private RecipeRow smallRow;
    [SerializeField] private RecipeRow mediumRow;
    [SerializeField] private RecipeRow largeRow;
    private ResourceManager _resources;
    private PlayerController _player;
    private InteractionManager _interaction;
    private SettingsMenu _settings;
    private CursorLockMode _previousLock;
    private bool _previousVisibility;
    private bool _isOpen;

    private void Start()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            BindPlayer(player);
        }

        closeButton.onClick.AddListener(Close);
        smallRow.craftButton.onClick.AddListener(() => Craft(smallGift));
        mediumRow.craftButton.onClick.AddListener(() => Craft(mediumGift));
        largeRow.craftButton.onClick.AddListener(() => Craft(largeGift));
    }

    private void BindPlayer(PlayerController player)
    {
        _player = player;
        _resources = player.GetComponent<ResourceManager>();
        _interaction = player.GetComponent<InteractionManager>();
        _settings = player.GetComponentInChildren<SettingsMenu>();
    }

    public void Interact(GameObject interactor)
    {
        if (_isOpen || !isActiveAndEnabled || Time.timeScale == 0f || interactor == null)
        {
            return;
        }

        if (_player == null || _player.gameObject != interactor)
        {
            if (!interactor.TryGetComponent(out PlayerController player))
            {
                return;
            }
            BindPlayer(player);
        }

        if (_resources == null || _interaction == null || giftSpawn == null)
        {
            return;
        }

        _isOpen = true;
        _previousLock = Cursor.lockState;
        _previousVisibility = Cursor.visible;
        _player.FreezePlayer(true);
        _interaction.enabled = false;
        if (_settings != null)
        {
            _settings.enabled = false;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Refresh();
        menu.SetActive(true);
    }

    private void Craft(Recipe recipe)
    {
        if (!_isOpen || _resources == null || giftSpawn == null || !recipe.CanCraft(_resources))
        {
            return;
        }

        Instantiate(recipe.prefab, giftSpawn.position, giftSpawn.rotation * recipe.prefab.transform.localRotation);
        _resources.RemoveResource(ResourceType.Organics, recipe.organics);
        _resources.RemoveResource(ResourceType.Metals, recipe.metals);
        _resources.RemoveResource(ResourceType.Plastics, recipe.plastics);
        Refresh();
    }

    private void Refresh()
    {
        organicsCount.text = _resources.Organics.ToString();
        metalsCount.text = _resources.Metals.ToString();
        plasticsCount.text = _resources.Plastics.ToString();
        smallRow.Refresh(smallGift, _resources);
        mediumRow.Refresh(mediumGift, _resources);
        largeRow.Refresh(largeGift, _resources);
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
