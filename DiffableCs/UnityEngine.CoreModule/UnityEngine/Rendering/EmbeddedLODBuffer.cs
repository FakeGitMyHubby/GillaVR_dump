namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct EmbeddedLODBuffer
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_FadeTransitionWidths>e__FixedBuffer
	{
		public ushort FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_RendererCounts>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(BatchRendererGroup batchRendererGroup) { }

	}

	[FixedBuffer(typeof(ushort), 8)]
	private <m_ScreenRelativeTransitionHeights>e__FixedBuffer m_ScreenRelativeTransitionHeights; //Field offset: 0x0
	[FixedBuffer(typeof(ushort), 8)]
	private <m_FadeTransitionWidths>e__FixedBuffer m_FadeTransitionWidths; //Field offset: 0x10
	[FixedBuffer(typeof(byte), 8)]
	private <m_RendererCounts>e__FixedBuffer m_RendererCounts; //Field offset: 0x20
	private byte m_Length; //Field offset: 0x28

	public int Length
	{
		 get { } //Length: 8
	}

	public int get_Length() { }

	public float GetFadeTransitionWidth(int index) { }

	public int GetRendererCount(int index) { }

	public float GetScreenRelativeTransitionHeight(int index) { }

	private static float MapUShortToFloat01(ushort x) { }

}

