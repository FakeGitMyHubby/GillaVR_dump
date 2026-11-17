namespace UnityEngine.Rendering;

internal struct LODGroupData
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <fadeTransitionWidth>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	internal static class ComputeTotalTreeCount_00000144$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static int Invoke(in NativeArray<InternalMeshRendererSettings> rendererSettings) { }

	}

	public const int k_MaxLODLevelsCount = null; //Field offset: 0x0
	public bool valid; //Field offset: 0x0
	public int lodCount; //Field offset: 0x4
	public int rendererCount; //Field offset: 0x8
	[FixedBuffer(typeof(float), 8)]
	public <screenRelativeTransitionHeights>e__FixedBuffer screenRelativeTransitionHeights; //Field offset: 0xC
	[FixedBuffer(typeof(float), 8)]
	public <fadeTransitionWidth>e__FixedBuffer fadeTransitionWidth; //Field offset: 0x2C

}

