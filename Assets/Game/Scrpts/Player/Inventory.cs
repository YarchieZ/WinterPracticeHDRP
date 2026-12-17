using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class InventorySlot
{
    [SerializeField] private GameObject slot;
    public ResourceType resourceType;
    public Image image;
    public TextMeshProUGUI tmp;
    public int value;
    public bool isBlocked;

    public void SetActive(bool active)
    {
        slot.SetActive(active);
    }
}

public class Inventory : MonoBehaviour
{
    [SerializeField] private InventorySlot[] slots;
    [SerializeField] private Sprite organics;
    [SerializeField] private Sprite metals;
    [SerializeField] private Sprite plastic;
    private ResourceManager _resourceManager;

    public void SetPlayer(ResourceManager resourceManager)
    {
        _resourceManager = resourceManager;
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].SetActive(i < _resourceManager.SlotCount);
        }
    }

    public void SaveRoundInfo()
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.isBlocked)
            {
                _resourceManager.AddResource(slot.resourceType, slot.value);
            }
        }
    }

    public bool AddItem(ResourceType type, int value)
    {
        for (int i = 0; i < _resourceManager.SlotCount; i++)
        {
            InventorySlot slot = slots[i];
            if (slot.isBlocked) continue;

            slot.resourceType = type;
            slot.value = value;
            slot.tmp.text = value.ToString();
            slot.tmp.gameObject.SetActive(true);
            slot.isBlocked = true;
            SelectSprite(type, slot.image);
            return true;
        }
        return false;
    }

    private void SelectSprite(ResourceType type, Image image)
    {
        image.gameObject.SetActive(true);
        if (type == ResourceType.Metals)
        {
            image.sprite = metals;
        }
        else if (type == ResourceType.Plastics)
        {
            image.sprite = plastic;
        }
        else
        {
            image.sprite = organics;
        }
        
    }
    
}
