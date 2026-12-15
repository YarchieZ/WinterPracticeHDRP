using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

internal sealed class InteractionOutlinePass : ScriptableRenderPass
{
    private readonly Material _material;
    private readonly List<Renderer> _renderers = new List<Renderer>();

    private class MaskData
    {
        internal List<Renderer> renderers;
        internal Material material;
        internal int cameraLayers;
    }

    private class OutlineData
    {
        internal TextureHandle distances;
        internal Material material;
    }

    internal InteractionOutlinePass(Material material)
    {
        _material = material;
        renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
    }

    internal void SetTarget(GameObject target)
    {
        _renderers.Clear();
        if (target != null)
        {
            target.GetComponentsInChildren(true, _renderers);
        }
    }

    public override void RecordRenderGraph(RenderGraph graph, ContextContainer frameData)
    {
        UniversalResourceData resources = frameData.Get<UniversalResourceData>();
        TextureDesc desc = resources.activeColorTexture.GetDescriptor(graph);
        desc.format = GraphicsFormat.R8_UNorm;
        desc.name = "Interaction silhouette";
        desc.clearBuffer = true;
        desc.clearColor = Color.clear;
        TextureHandle mask = graph.CreateTexture(desc);

        using (var builder = graph.AddRasterRenderPass<MaskData>(desc.name, out var data))
        {
            data.renderers = _renderers;
            data.material = _material;
            data.cameraLayers = frameData.Get<UniversalCameraData>().camera.cullingMask;
            builder.SetRenderAttachment(mask, 0);
            builder.SetRenderAttachmentDepth(resources.activeDepthTexture, AccessFlags.Read);
            builder.SetRenderFunc(static (MaskData pass, RasterGraphContext context) =>
            {
                foreach (Renderer renderer in pass.renderers)
                {
                    if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy ||
                        renderer.forceRenderingOff || renderer.shadowCastingMode == ShadowCastingMode.ShadowsOnly ||
                        (pass.cameraLayers & (1 << renderer.gameObject.layer)) == 0)
                    {
                        continue;
                    }

                    Mesh mesh = null;
                    if (renderer is SkinnedMeshRenderer skinned)
                    {
                        mesh = skinned.sharedMesh;
                    }
                    else if (renderer is MeshRenderer && renderer.TryGetComponent(out MeshFilter filter))
                    {
                        mesh = filter.sharedMesh;
                    }

                    if (mesh != null)
                    {
                        for (int i = 0; i < mesh.subMeshCount; i++)
                        {
                            context.cmd.DrawRenderer(renderer, pass.material, i, 0);
                        }
                    }
                }
            });
        }

        desc.name = "Interaction horizontal distance";
        desc.clearBuffer = false;
        TextureHandle distances = graph.CreateTexture(desc);
        graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(mask, distances, _material, 1), desc.name);

        using (var builder = graph.AddRasterRenderPass<OutlineData>("Interaction outline", out var data))
        {
            data.distances = distances;
            data.material = _material;
            builder.UseTexture(distances);
            builder.SetRenderAttachment(resources.activeColorTexture, 0, AccessFlags.ReadWrite);
            builder.SetRenderFunc(static (OutlineData pass, RasterGraphContext context) =>
            {
                Blitter.BlitTexture(context.cmd, pass.distances, new Vector4(1, 1, 0, 0), pass.material, 2);
            });
        }
    }
}
