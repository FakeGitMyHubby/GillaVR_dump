namespace UnityEngine;

[NativeClass("RenderingLayerMask", "struct RenderingLayerMask;")]
[NativeHeader("Runtime/Graphics/RenderingLayerMask.h")]
[NativeHeader("Runtime/BaseClasses/TagManager.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct RenderingLayerMask
{
	[CompilerGenerated]
	private static readonly RenderingLayerMask <defaultRenderingLayerMask>k__BackingField; //Field offset: 0x0
	[NativeName("m_Bits")]
	private uint m_Bits; //Field offset: 0x0

	public static RenderingLayerMask defaultRenderingLayerMask
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static RenderingLayerMask() { }

	[CompilerGenerated]
	public static RenderingLayerMask get_defaultRenderingLayerMask() { }

	[StaticAccessor("GetTagManager()", 0)]
	public static int GetDefinedRenderingLayerCount() { }

	[StaticAccessor("GetTagManager()", 0)]
	public static string[] GetDefinedRenderingLayerNames() { }

	[StaticAccessor("GetTagManager()", 0)]
	public static uint GetDefinedRenderingLayersCombinedMaskValue() { }

	[StaticAccessor("GetTagManager()", 0)]
	public static int GetRenderingLayerCount() { }

	public static uint op_Implicit(RenderingLayerMask mask) { }

	public static RenderingLayerMask op_Implicit(uint intVal) { }

	public static int op_Implicit(RenderingLayerMask mask) { }

	[NativeMethod("RenderingLayerToString")]
	[StaticAccessor("GetTagManager()", 0)]
	public static string RenderingLayerToName(int layer) { }

	private static void RenderingLayerToName_Injected(int layer, out ManagedSpanWrapper ret) { }

}

