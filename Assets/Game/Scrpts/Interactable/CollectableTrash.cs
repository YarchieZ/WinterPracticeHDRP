using UnityEngine;

public class CollectableTrash : MonoBehaviour, IInteractable
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private ResourceType resourceType;
    [SerializeField] private int value;

    public void Interact()
    {
        inventory.AddItem(resourceType, value);
        Destroy(gameObject);
    }
}
