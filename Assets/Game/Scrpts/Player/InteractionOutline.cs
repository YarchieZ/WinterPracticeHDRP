using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(InteractionManager))]
public class InteractionOutline : MonoBehaviour
{
    [SerializeField] private Color itemColor = Color.white;
    [SerializeField] private Color healthItemColor = Color.green;
    [SerializeField] private Color enemyColor = Color.red;
    [SerializeField] private int outlineWidth = 3;

    private InteractionManager _interactionManager;
    private GameObject _outlinedTarget;
    private int _healthItemLayer;
    private int _enemyLayer;
    private CanvasGroup[] _uiGroups;
    private Material _outlineMaterial;
    private InteractionOutlinePass _outlinePass;

    private void OnEnable()
    {
        _interactionManager = GetComponent<InteractionManager>();
        _healthItemLayer = LayerMask.NameToLayer("HealthItem");
        _enemyLayer = LayerMask.NameToLayer("Enemy");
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
        _outlinedTarget = null;
    }

    private void DrawOutline(ScriptableRenderContext context, Camera camera)
    {
        if (camera != _interactionManager.InteractionCamera)
        {
            return;
        }

        GameObject target = _interactionManager.CurrentTarget;
        if (_outlinedTarget != target)
        {
            _outlinedTarget = target;
            _outlinePass.SetTarget(target);
        }

        if (target == null || outlineWidth == 0 || IsMenuVisible(camera))
        {
            return;
        }

        Color color = GetOutlineColor(target.layer);
        if (color.a == 0)
        {
            return;
        }

        _outlineMaterial.SetColor("_OutlineColor", color);
        _outlineMaterial.SetFloat("_OutlineWidth", outlineWidth);
        camera.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(_outlinePass);
    }

    private Color GetOutlineColor(int layer)
    {
        if (layer == _healthItemLayer)
        {
            return healthItemColor;
        }
        if (layer == _enemyLayer)
        {
            return enemyColor;
        }
        return itemColor;
    }

    private bool IsMenuVisible(Camera camera)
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
            if (RectTransformUtility.RectangleContainsScreenPoint(rect, camera.pixelRect.center, uiCamera))
            {
                return true;
            }
        }

        return false;
    }
}
