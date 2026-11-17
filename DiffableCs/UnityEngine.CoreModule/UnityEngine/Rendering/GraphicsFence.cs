namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/GPUFence.h")]
[UsedByNativeCode]
public struct GraphicsFence
{
	internal nint m_Ptr; //Field offset: 0x0
	internal int m_Version; //Field offset: 0x8
	internal GraphicsFenceType m_FenceType; //Field offset: 0xC

	private int GetPlatformNotSupportedVersion() { }

	[FreeFunction("GPUFenceInternals::GetVersionNumber", ThrowsException = True)]
	private static int GetVersionNumber(nint fencePtr) { }

	internal void InitPostAllocation() { }

	internal bool IsFencePending() { }

	internal void Validate() { }

}

