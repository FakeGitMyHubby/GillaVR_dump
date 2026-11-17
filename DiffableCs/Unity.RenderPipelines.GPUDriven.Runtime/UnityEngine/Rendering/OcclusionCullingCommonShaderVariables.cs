namespace UnityEngine.Rendering;

[GenerateHLSL(0, True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@9fe9377312a8\\Runtime\\GPUDriven\\Culling\\OcclusionCullingCommonShaderVariables.cs", needAccessors = False, generateCBuffer = True)]
internal struct OcclusionCullingCommonShaderVariables
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <_FacingDirWorldSpace>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <_OccluderMipBounds>e__FixedBuffer
	{
		public uint FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <_RadialDirWorldSpace>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <_ViewOriginWorldSpace>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<OccluderOverlayPassData, RasterGraphContext> <>9__34_0; //Field offset: 0x8
		public static BaseRenderFunc<UpdateOccludersPassData, ComputeGraphContext> <>9__39_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <RenderDebugOccluderOverlay>b__34_0(OccluderOverlayPassData data, RasterGraphContext ctx) { }

		internal void <UpdateInstanceOccluders>b__39_0(UpdateOccludersPassData data, ComputeGraphContext context) { }

	}

	[FixedBuffer(typeof(uint), 32)]
	[HLSLArray(8, typeof(ShaderGenUInt4))]
	public <_OccluderMipBounds>e__FixedBuffer _OccluderMipBounds; //Field offset: 0x0
	[FixedBuffer(typeof(float), 96)]
	[HLSLArray(6, typeof(Matrix4x4))]
	public <_ViewProjMatrix>e__FixedBuffer _ViewProjMatrix; //Field offset: 0x80
	[FixedBuffer(typeof(float), 24)]
	[HLSLArray(6, typeof(Vector4))]
	public <_ViewOriginWorldSpace>e__FixedBuffer _ViewOriginWorldSpace; //Field offset: 0x200
	[FixedBuffer(typeof(float), 24)]
	[HLSLArray(6, typeof(Vector4))]
	public <_FacingDirWorldSpace>e__FixedBuffer _FacingDirWorldSpace; //Field offset: 0x260
	[FixedBuffer(typeof(float), 24)]
	[HLSLArray(6, typeof(Vector4))]
	public <_RadialDirWorldSpace>e__FixedBuffer _RadialDirWorldSpace; //Field offset: 0x2C0
	public Vector4 _DepthSizeInOccluderPixels; //Field offset: 0x320
	public Vector4 _OccluderDepthPyramidSize; //Field offset: 0x330
	public uint _OccluderMipLayoutSizeX; //Field offset: 0x340
	public uint _OccluderMipLayoutSizeY; //Field offset: 0x344
	public uint _OcclusionTestDebugFlags; //Field offset: 0x348
	public uint _OcclusionCullingCommonPad0; //Field offset: 0x34C
	public int _OcclusionTestCount; //Field offset: 0x350
	public int _OccluderSubviewIndices; //Field offset: 0x354
	public int _CullingSplitIndices; //Field offset: 0x358
	public int _CullingSplitMask; //Field offset: 0x35C

	internal OcclusionCullingCommonShaderVariables(in OccluderContext occluderCtx, in InstanceOcclusionTestSubviewSettings subviewSettings, bool occlusionOverlayCountVisible, bool overrideOcclusionTestToAlwaysPass) { }

}

