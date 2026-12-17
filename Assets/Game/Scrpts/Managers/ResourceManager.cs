using System;
using UnityEngine;

public enum ResourceType
{
    Organics,
    Plastics,
    Metals
}

public class ResourceManager : MonoBehaviour
{
    public int Organics { get; private set; }
    public int Plastics { get; private set; }
    public int Metals { get; private set; }
    public int SlotCount { get; private set; } = 3;

    public void AddSlot()
    {
        if (SlotCount < 5) SlotCount++;
    }

    public void SetResource(ResourceType resourceType, int value)
    {
        if (resourceType == ResourceType.Organics)
        {
            Organics = value;
        }
        else if (resourceType == ResourceType.Plastics)
        {
            Plastics = value;
        }
        else if (resourceType == ResourceType.Metals)
        {
            Metals = value;
        }
    }

    public void AddResource(ResourceType resourceType, int value)
    {
        if (resourceType == ResourceType.Organics)
        {
            Organics += value;
        }
        else if (resourceType == ResourceType.Plastics)
        {
            Plastics += value;
        }
        else if (resourceType == ResourceType.Metals)
        {
            Metals += value;
        }
    }
    public void RemoveResource(ResourceType resourceType, int value)
    {
        if (resourceType == ResourceType.Organics)
        {
            Organics -= value;
        }
        else if (resourceType == ResourceType.Plastics)
        {
            Plastics -= value;
        }
        else if (resourceType == ResourceType.Metals)
        {
            Metals -= value;
        }
    }
}
