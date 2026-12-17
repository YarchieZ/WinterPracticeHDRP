using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

[ExecuteAlways]
[DisallowMultipleComponent]
public class WinterFog : MonoBehaviour
{
    [SerializeField] private Material fogMaterial;
    private FogPass pass;

    private void OnEnable()
    {
        pass = new FogPass();
        RenderPipelineManager.beginCameraRendering += DrawFog;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= DrawFog;
    }

    private void DrawFog(ScriptableRenderContext context, Camera camera)
    {
        if (!fogMaterial || gameObject.scene != SceneManager.GetActiveScene() || camera.orthographic)
            return;

        if (camera.cameraType != CameraType.Game && camera.cameraType != CameraType.SceneView)
            return;

        if (!camera.TryGetComponent(out UniversalAdditionalCameraData data) || data.renderType == CameraRenderType.Overlay)
            return;

        pass.material = fogMaterial;
        data.scriptableRenderer.EnqueuePass(pass);
    }

    private sealed class FogPass : ScriptableRenderPass
    {
        internal Material material;

        private class PassData
        {
            internal Material material;
        }

        internal FogPass()
        {
            renderPassEvent = RenderPassEvent.AfterRenderingSkybox;
            ConfigureInput(ScriptableRenderPassInput.Depth);
        }

        public override void RecordRenderGraph(RenderGraph graph, ContextContainer frameData)
        {
            UniversalResourceData resources = frameData.Get<UniversalResourceData>();
            if (!resources.cameraDepthTexture.IsValid()) return;

            using (var builder = graph.AddRasterRenderPass<PassData>("Winter fog", out var data))
            {
                data.material = material;
                builder.UseTexture(resources.cameraDepthTexture);
                builder.SetRenderAttachment(resources.activeColorTexture, 0, AccessFlags.ReadWrite);
                builder.SetRenderFunc(static (PassData fog, RasterGraphContext context) =>
                {
                    Blitter.BlitTexture(context.cmd, new Vector4(1, 1, 0, 0), fog.material, 0);
                });
            }
        }
    }
}
