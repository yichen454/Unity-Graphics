#if UNITY_EDITOR
using System.Reflection;
using UnityEditor.Rendering;
using UnityEngine.Rendering;

namespace Unity.RenderPipelines.Core.Runtime.Shared.Bridge
{
    internal static class RenderPipelineEditorUtilityBridge
    {
        private const BindingFlags MethodFlags =
            BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        private static readonly MethodInfo s_TryMigrateRenderingLayers =
            typeof(RenderPipelineEditorUtility).GetMethod(
                "TryMigrateRenderingLayersToTagManager", MethodFlags);

        private static readonly MethodInfo s_ClearMigratedRenderPipelines =
            typeof(RenderPipelineEditorUtility).GetMethod(
                "ClearMigratedRenderPipelines", MethodFlags);

        internal static bool TryMigrateRenderingLayersToTagManager<T>(
            string[] renderingLayerNames)
            where T : RenderPipeline
        {
            if (s_TryMigrateRenderingLayers == null)
                return false;

            var method = s_TryMigrateRenderingLayers.MakeGenericMethod(typeof(T));
            return (bool)method.Invoke(null, new object[] { renderingLayerNames });
        }

        internal static void ClearMigratedRenderPipelines()
        {
            s_ClearMigratedRenderPipelines?.Invoke(null, null);
        }
    }
}
#endif