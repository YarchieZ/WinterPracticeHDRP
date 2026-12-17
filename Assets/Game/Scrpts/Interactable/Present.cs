using UnityEngine;

public class Present : MonoBehaviour, IInteractable
{
    public void Interact(GameObject interactor)
    {
        interactor.GetComponent<PlayerPresents>().Take(this);
    }
}
