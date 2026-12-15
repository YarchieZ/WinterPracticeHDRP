using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public interface IInteractable
{
    public void Interact();
}

[DefaultExecutionOrder(10)]
public class InteractionManager : MonoBehaviour
{
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private Color outlineColor = Color.white;
    [SerializeField] private int outlineWidth = 3;

    private GameObject _currentLookingAt;
    private bool _interactPressed;
    private Camera _camera;
    private CanvasGroup[] _uiGroups;
    private Material _outlineMaterial;
    private InteractionOutlinePass _outlinePass;

    private void OnEnable()
    {
        _camera = Camera.main;
        _uiGroups = FindObjectsByType<CanvasGroup>(FindObjectsInactive.Include);
        _outlineMaterial = CoreUtils.CreateEngineMaterial(Resources.Load<Shader>("InteractionOutline"));
        _outlinePass = new InteractionOutlinePass(_outlineMaterial);
        RenderPipelineManager.beginCameraRendering += DrawOutline;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= DrawOutline;
        CoreUtils.Destroy(_outlineMaterial);
        _outlinePass = null;
        _currentLookingAt = null;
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
        if (_camera == null)
        {
            _camera = Camera.main;
        }

        GameObject target = FindTarget();
        if (_currentLookingAt != target)
        {
            _currentLookingAt = target;
            _outlinePass.SetTarget(target);
        }

        if (_interactPressed)
        {
            _interactPressed = false;
            if (target != null)
            {
                IInteractable[] interactables = target.GetComponents<IInteractable>();
                if (interactables == null) return;
                foreach (IInteractable interactable in interactables)
                {
                    interactable.Interact();   
                }
            }
        }
    }

    private GameObject FindTarget()
    {
        if (_camera == null || !Physics.Raycast(_camera.transform.position, _camera.transform.forward,
            out RaycastHit hit, interactionDistance))
        {
            return null;
        }
        for (Transform part = hit.collider.transform; part != null; part = part.parent)
        {
            if (part.CompareTag("Interactable"))
            {
                return part.gameObject;
            }
        }
        return null;
    }

    private bool IsMenuVisible()
    {
        foreach (CanvasGroup group in _uiGroups)
        {
            if (group == null || !group.isActiveAndEnabled || group.alpha <= 0 ||
                !(group.transform is RectTransform rect))
            {
                continue;
            }

            Canvas canvas = group.GetComponentInParent<Canvas>();
            if (canvas == null || !canvas.isActiveAndEnabled || canvas.renderMode == RenderMode.WorldSpace)
            {
                continue;
            }

            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (RectTransformUtility.RectangleContainsScreenPoint(rect, _camera.pixelRect.center, uiCamera))
            {
                return true;
            }
        }

        return false;
    }

    private void DrawOutline(ScriptableRenderContext context, Camera camera)
    {
        if (camera != _camera || _currentLookingAt == null || outlineWidth == 0 || outlineColor.a == 0 ||
            IsMenuVisible())
        {
            return;
        }
        _outlineMaterial.SetColor("_OutlineColor", outlineColor);
        _outlineMaterial.SetFloat("_OutlineWidth", outlineWidth);
        camera.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(_outlinePass);
    }
}
