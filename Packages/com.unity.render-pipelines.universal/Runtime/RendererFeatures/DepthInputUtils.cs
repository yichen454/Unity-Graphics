using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DepthInputUtils
{
    public static bool IsSupported()
    {
        return ScriptableRenderer.current is UniversalRenderer { useTileOnlyMode: true } &&
               SystemInfo.supportsDepthAttachmentAsInputAttachment;
    }
}
