using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class PreRenderSettingFeature : ScriptableRendererFeature
{
    [SerializeField] PreRenderSettingFeatureSettings settings = new PreRenderSettingFeatureSettings();
    PreRenderSettingFeaturePass m_ScriptablePass;

    internal bool enableDepthInputAttachment => settings.enableDepthInputAttachment;

    /// <inheritdoc/>
    public override void Create()
    {
        m_ScriptablePass = new PreRenderSettingFeaturePass(settings);
    }

    /// <inheritdoc/>
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(m_ScriptablePass);
    }

    [Serializable]
    public class PreRenderSettingFeatureSettings
    {
        public RenderPassEvent renderPassEvent = RenderPassEvent.BeforeRendering;
        public bool enableDepthInputAttachment = true;
    }

    sealed class PreRenderSettingFeaturePass : ScriptableRenderPass
    {
        readonly PreRenderSettingFeatureSettings m_Settings;

        public PreRenderSettingFeaturePass(PreRenderSettingFeatureSettings settings)
        {
            m_Settings = settings;
            renderPassEvent = settings.renderPassEvent;
        }

        sealed class PassData
        {
            internal bool enableDepthInputAttachment;
            internal int msaaSamples;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            using var builder = renderGraph.AddRasterRenderPass<PassData>(nameof(PreRenderSettingFeaturePass), out var passData);
            var cameraData = frameData.Get<UniversalCameraData>();
            passData.enableDepthInputAttachment = m_Settings.enableDepthInputAttachment &&
                DepthInputUtils.IsSupported() && !UniversalRenderer.IsOffscreenDepthTexture(cameraData);
            passData.msaaSamples = cameraData.cameraTargetDescriptor.msaaSamples;

            builder.AllowPassCulling(false);
            builder.AllowGlobalStateModification(true);
            builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
            {
                context.cmd.SetKeyword(ShaderGlobalKeywords.DEPTH_AS_INPUT_ATTACHMENT,
                    data.enableDepthInputAttachment && data.msaaSamples == 1);
                context.cmd.SetKeyword(ShaderGlobalKeywords.DEPTH_AS_INPUT_ATTACHMENT_MSAA,
                    data.enableDepthInputAttachment && data.msaaSamples > 1);
            });
        }
    }
}
