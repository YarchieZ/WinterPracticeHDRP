using UnityEngine;

public class CollectableTrash : MonoBehaviour, IInteractable
{
    private Inventory _inventory;
    [SerializeField] private ResourceType resourceType;
    [SerializeField] private int value;


    public void Init(Inventory inv)
    {
        _inventory = inv;
    }
    public void Interact(GameObject interactor)
    {
        if (_inventory.AddItem(resourceType, value))
        {
            Destroy(gameObject);
        }
    }
}
