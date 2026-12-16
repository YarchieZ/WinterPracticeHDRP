using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable
{
    public void Interact(GameObject interactor);
}
public class InteractionManager : MonoBehaviour
{
    [SerializeField] private float interactionDistance = 3f;

    internal GameObject CurrentTarget { get; private set; }
    internal Camera InteractionCamera { get; private set; }

    private int _interactionLayers;
    private bool _interactPressed;

    private void OnEnable()
    {
        _interactionLayers = LayerMask.GetMask("Item", "HealthItem", "Enemy");
        InteractionCamera = Camera.main;
    }

    private void OnDisable()
    {
        CurrentTarget = null;
        _interactPressed = false;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (isActiveAndEnabled && context.performed)
        {
            _interactPressed = true;
        }
    }

    private void Update()
    {
        if (InteractionCamera == null)
        {
            InteractionCamera = Camera.main;
        }

        CurrentTarget = FindTarget();
        if (!_interactPressed)
        {
            return;
        }

        _interactPressed = false;
        if (CurrentTarget == null)
        {
            return;
        }

        foreach (IInteractable interactable in CurrentTarget.GetComponents<IInteractable>())
        {
            interactable.Interact(gameObject);
        }
    }

    private GameObject FindTarget()
    {
        if (InteractionCamera == null || !Physics.Raycast(InteractionCamera.transform.position,
            InteractionCamera.transform.forward, out RaycastHit hit, interactionDistance))
        {
            return null;
        }
        for (Transform part = hit.collider.transform; part != null; part = part.parent)
        {
            if ((_interactionLayers & (1 << part.gameObject.layer)) != 0)
            {
                return part.gameObject;
            }
        }
        return null;
    }
}
