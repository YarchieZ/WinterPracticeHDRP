using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ControlPanel : MonoBehaviour, IInteractable
{
    [Serializable]
    private class Price
    {
        [SerializeField] private int organics;
        [SerializeField] private int metals;
        [SerializeField] private int plastics;

        public bool CanBuy(ResourceManager resources)
        {
            return resources.Organics >= organics && resources.Metals >= metals && resources.Plastics >= plastics;
        }

        public void Pay(ResourceManager resources)
        {
            resources.RemoveResource(ResourceType.Organics, organics);
            resources.RemoveResource(ResourceType.Metals, metals);
            resources.RemoveResource(ResourceType.Plastics, plastics);
        }

        public void Show(ResourceManager resources, TMP_Text organicText, TMP_Text metalText, TMP_Text plasticText)
        {
            ShowCost(organicText, organics, resources.Organics);
            ShowCost(metalText, metals, resources.Metals);
            ShowCost(plasticText, plastics, resources.Plastics);
        }

        private void ShowCost(TMP_Text text, int cost, int available)
        {
            text.text = cost.ToString();
            text.color = available >= cost ? Color.white : new Color32(255, 135, 120, 255);
        }
    }

    [SerializeField] private float speedIncrease;
    [SerializeField] private Price speedLevel1;
    [SerializeField] private Price speedLevel2;
    [SerializeField] private Price speedLevel3;
    [SerializeField] private Price flashlightPrice;
    [SerializeField] private Price fourthSlotPrice;
    [SerializeField] private Price fifthSlotPrice;
    [SerializeField] private Price gunPrice;
    [SerializeField] private Price ammoPrice;
    [SerializeField] private GameObject menu;
    [SerializeField] private Button closeButton;
    [SerializeField] private TMP_Text organicsCount;
    [SerializeField] private TMP_Text metalsCount;
    [SerializeField] private TMP_Text plasticsCount;

    [SerializeField] private TMP_Text speedLevel;
    [SerializeField] private TMP_Text speedOrganics;
    [SerializeField] private TMP_Text speedMetals;
    [SerializeField] private TMP_Text speedPlastics;
    [SerializeField] private Button speedButton;
    [SerializeField] private TMP_Text speedLabel;

    [SerializeField] private TMP_Text lightOrganics;
    [SerializeField] private TMP_Text lightMetals;
    [SerializeField] private TMP_Text lightPlastics;
    [SerializeField] private Button lightButton;
    [SerializeField] private TMP_Text lightLabel;

    [SerializeField] private TMP_Text slotCount;
    [SerializeField] private TMP_Text slotOrganics;
    [SerializeField] private TMP_Text slotMetals;
    [SerializeField] private TMP_Text slotPlastics;
    [SerializeField] private Button slotButton;
    [SerializeField] private TMP_Text slotLabel;

    [SerializeField] private TMP_Text gunCapacity;
    [SerializeField] private TMP_Text gunOrganics;
    [SerializeField] private TMP_Text gunMetals;
    [SerializeField] private TMP_Text gunPlastics;
    [SerializeField] private Button gunButton;
    [SerializeField] private TMP_Text gunLabel;

    private PlayerController _player;
    private FlashLight _flashLight;
    private SnowGun _gun;
    private ResourceManager _resources;

    private void Start()
    {
        closeButton.onClick.AddListener(Close);
        speedButton.onClick.AddListener(BuySpeed);
        lightButton.onClick.AddListener(BuyFlashlight);
        slotButton.onClick.AddListener(BuySlot);
        gunButton.onClick.AddListener(BuyGunUpgrade);
    }

    public void Interact(GameObject interactor)
    {
        if (Time.timeScale == 0f) return;

        _player = interactor.GetComponent<PlayerController>();
        _flashLight = interactor.GetComponent<FlashLight>();
        _gun = interactor.GetComponent<SnowGun>();
        _resources = interactor.GetComponent<ResourceManager>();
        Refresh();
        SetMenu(true);
    }

    private void SetMenu(bool open)
    {
        _player.FreezePlayer(open);
        _player.GetComponent<InteractionManager>().enabled = !open;
        _player.GetComponentInChildren<SettingsMenu>().enabled = !open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
        menu.SetActive(open);
    }

    private Price GetSpeedPrice()
    {
        if (_player.SpeedLevel == 0) return speedLevel1;
        if (_player.SpeedLevel == 1) return speedLevel2;
        return speedLevel3;
    }

    private void BuySpeed()
    {
        if (_player.SpeedLevel >= 3) return;

        Price price = GetSpeedPrice();
        if (!price.CanBuy(_resources)) return;

        price.Pay(_resources);
        _player.UpgradeSpeed(speedIncrease);
        Refresh();
    }

    private void BuyFlashlight()
    {
        if (_flashLight.IsFixed || !flashlightPrice.CanBuy(_resources)) return;

        flashlightPrice.Pay(_resources);
        _flashLight.FixFlashLight();
        Refresh();
    }

    private Price GetSlotPrice()
    {
        if (_resources.SlotCount == 3) return fourthSlotPrice;
        return fifthSlotPrice;
    }

    private void BuySlot()
    {
        if (_resources.SlotCount >= 5) return;

        Price price = GetSlotPrice();
        if (!price.CanBuy(_resources)) return;

        price.Pay(_resources);
        _resources.AddSlot();
        Refresh();
    }

    private Price GetGunPrice()
    {
        return _gun.Capacity == 0 ? gunPrice : ammoPrice;
    }

    private void BuyGunUpgrade()
    {
        Price price = GetGunPrice();
        if (_gun.Capacity == _gun.NextCapacity || !price.CanBuy(_resources)) return;

        price.Pay(_resources);
        _gun.Upgrade();
        Refresh();
    }

    private void RefreshGun()
    {
        int capacity = _gun.Capacity;
        if (capacity == _gun.NextCapacity)
        {
            gunCapacity.text = capacity + " SNOWBALLS";
            gunOrganics.text = gunMetals.text = gunPlastics.text = "";
            gunButton.interactable = false;
            gunLabel.text = "MAX";
            return;
        }

        Price price = GetGunPrice();
        price.Show(_resources, gunOrganics, gunMetals, gunPlastics);
        gunCapacity.text = capacity == 0 ? _gun.NextCapacity + " SNOWBALLS" : "AMMO " + capacity + "  +" + (_gun.NextCapacity - capacity);
        gunButton.interactable = price.CanBuy(_resources);
        gunLabel.text = capacity == 0 ? "UNLOCK" : "UPGRADE";
        if (!gunButton.interactable) gunLabel.text = "NEED MORE";
    }

    private void Refresh()
    {
        organicsCount.text = _resources.Organics.ToString();
        metalsCount.text = _resources.Metals.ToString();
        plasticsCount.text = _resources.Plastics.ToString();
        RefreshGun();

        speedLevel.text = "LEVEL " + _player.SpeedLevel + "/3";
        if (_player.SpeedLevel >= 3)
        {
            speedOrganics.text = speedMetals.text = speedPlastics.text = "";
            speedButton.interactable = false;
            speedLabel.text = "MAX";
        }
        else
        {
            Price price = GetSpeedPrice();
            speedLevel.text += "  +" + speedIncrease.ToString("0.##");
            price.Show(_resources, speedOrganics, speedMetals, speedPlastics);
            speedButton.interactable = price.CanBuy(_resources);
            speedLabel.text = speedButton.interactable ? "UPGRADE" : "NEED MORE";
        }

        if (_flashLight.IsFixed)
        {
            lightOrganics.text = lightMetals.text = lightPlastics.text = "";
            lightButton.interactable = false;
            lightLabel.text = "FIXED";
        }
        else
        {
            flashlightPrice.Show(_resources, lightOrganics, lightMetals, lightPlastics);
            lightButton.interactable = flashlightPrice.CanBuy(_resources);
            lightLabel.text = lightButton.interactable ? "FIX" : "NEED MORE";
        }

        slotCount.text = "SLOTS " + _resources.SlotCount + "/5";
        if (_resources.SlotCount >= 5)
        {
            slotOrganics.text = slotMetals.text = slotPlastics.text = "";
            slotButton.interactable = false;
            slotLabel.text = "MAX";
        }
        else
        {
            Price price = GetSlotPrice();
            slotCount.text += "  +1";
            price.Show(_resources, slotOrganics, slotMetals, slotPlastics);
            slotButton.interactable = price.CanBuy(_resources);
            slotLabel.text = slotButton.interactable ? "EXPAND" : "NEED MORE";
        }
    }

    private void LateUpdate()
    {
        if (menu.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    private void Close()
    {
        SetMenu(false);
    }

    private void OnDisable()
    {
        if (menu != null && menu.activeSelf && _player != null)
        {
            Close();
        }
    }
}
