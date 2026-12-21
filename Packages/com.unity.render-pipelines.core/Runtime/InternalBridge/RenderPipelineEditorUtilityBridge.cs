
namespace UnityEngine.Rendering
{
#if UNITY_EDITOR
    internal static class RenderPipelineEditorUtilityBridge
    {
        internal static bool TryMigrateRenderingLayersToTagManager<T>(string[] renderingLayerNames)
            where T : RenderPipeline
        {
            return UnityEditor.Rendering.RenderPipelineEditorUtility.TryMigrateRenderingLayersToTagManager<T>(renderingLayerNames);
        }

        internal static void ClearMigratedRenderPipelines()
        {
            UnityEditor.Rendering.RenderPipelineEditorUtility.ClearMigratedRenderPipelines();
        }
    }
#endif
}
