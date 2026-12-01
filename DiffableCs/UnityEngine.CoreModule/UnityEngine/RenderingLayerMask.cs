namespace UnityEngine;

public struct RenderingLayerMask
{
	private static readonly RenderingLayerMask <defaultRenderingLayerMask>k__BackingField; //Field offset: 0x0
	private uint m_Bits; //Field offset: 0x0

	public static RenderingLayerMask defaultRenderingLayerMask
	{
		 get { } //Length: 88
	}

	private static RenderingLayerMask() { }

	public static RenderingLayerMask get_defaultRenderingLayerMask() { }

	public static int GetDefinedRenderingLayerCount() { }

	public static string[] GetDefinedRenderingLayerNames() { }

	public static uint GetDefinedRenderingLayersCombinedMaskValue() { }

	public static int GetRenderingLayerCount() { }

	public static uint op_Implicit(RenderingLayerMask mask) { }

	public static RenderingLayerMask op_Implicit(uint intVal) { }

	public static int op_Implicit(RenderingLayerMask mask) { }

	public static string RenderingLayerToName(int layer) { }

	private static void RenderingLayerToName_Injected(int layer, out ManagedSpanWrapper ret) { }

}

