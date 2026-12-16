using System;
using TMPro;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class InventorySlot
{
    public ResourceType resourceType;
    public Image image;
    public TextMeshProUGUI tmp;
    public int value;
    public bool isBlocked;

}
public class Inventory : MonoBehaviour
{
    [SerializeField] private  InventorySlot[] slots;
    [SerializeField] private Sprite organics;
    [SerializeField] private Sprite metals;
    [SerializeField] private Sprite plastic;
    private ResourceManager _resourceManager;

    public void SetPlayer(ResourceManager resourceManager)
    {
        _resourceManager = resourceManager;
        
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

    public void AddItem(ResourceType type, int value)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.isBlocked == false)
            {
                slot.resourceType = type;
                slot.value = value;
                slot.tmp.text = value.ToString();
                slot.tmp.gameObject.SetActive(true);
                slot.isBlocked = true;
                SelectSprite(type, slot.image);
                break;
            }
        }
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
