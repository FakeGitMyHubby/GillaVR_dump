namespace UnityEngine.VFX;

[NativeHeader("Modules/VFX/Public/VFXManager.h")]
[NativeHeader("Modules/VFX/Public/ScriptBindings/VFXManagerBindings.h")]
[RequiredByNativeCode]
[StaticAccessor("GetVFXManager()", 0)]
public static class VFXManager
{
	private static readonly VFXCameraXRSettings kDefaultCameraXRSettings; //Field offset: 0x0

	private static VFXManager() { }

	private static void Internal_ProcessCameraCommand(Camera cam, CommandBuffer cmd, VFXCameraXRSettings camXRSettings, nint cullResults, nint customPassCullResults) { }

	private static void Internal_ProcessCameraCommand_Injected(nint cam, nint cmd, in VFXCameraXRSettings camXRSettings, nint cullResults, nint customPassCullResults) { }

	public static VFXCameraBufferTypes IsCameraBufferNeeded(Camera cam) { }

	private static VFXCameraBufferTypes IsCameraBufferNeeded_Injected(nint cam) { }

	public static void ProcessCameraCommand(Camera cam, CommandBuffer cmd, VFXCameraXRSettings camXRSettings, CullingResults results) { }

	public static void SetCameraBuffer(Camera cam, VFXCameraBufferTypes type, Texture buffer, int x, int y, int width, int height) { }

	private static void SetCameraBuffer_Injected(nint cam, VFXCameraBufferTypes type, nint buffer, int x, int y, int width, int height) { }

}

