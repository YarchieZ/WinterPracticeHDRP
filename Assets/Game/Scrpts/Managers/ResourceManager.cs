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
