namespace UnityEngine.Rendering.Universal;

internal sealed class MotionBlurPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<LensFlareScreenSpacePassData, UnsafeGraphContext> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__9_0(LensFlareScreenSpacePassData data, UnsafeGraphContext context) { }

	}

	private class MotionBlurPassData
	{
		internal Material material; //Field offset: 0x10
		internal Camera camera; //Field offset: 0x18
		internal TextureHandle sourceTexture; //Field offset: 0x20
		internal int passIndex; //Field offset: 0x30
		internal float intensity; //Field offset: 0x34
		internal float clamp; //Field offset: 0x38
		internal bool enableAlphaOutput; //Field offset: 0x3C
		internal XRPass xr; //Field offset: 0x40

		public MotionBlurPassData() { }

	}

	public static class ShaderConstants
	{
		public static readonly int _ViewProjM; //Field offset: 0x0
		public static readonly int _PrevViewProjM; //Field offset: 0x4
		public static readonly int _ViewProjMStereo; //Field offset: 0x8
		public static readonly int _PrevViewProjMStereo; //Field offset: 0xC
		public static readonly int _Intensity; //Field offset: 0x10
		public static readonly int _Clamp; //Field offset: 0x14
		public static readonly int _SourceSize; //Field offset: 0x18

		private static ShaderConstants() { }

	}

	public static class ShaderPass
	{
		public const int k_CameraMotionBlurLow = null; //Field offset: 0x0
		public const int k_CameraMotionBlurMedium = null; //Field offset: 0x0
		public const int k_CameraMotionBlurHigh = null; //Field offset: 0x0
		public const int k_CameraAndObjectMotionBlurLow = null; //Field offset: 0x0
		public const int k_CameraAndObjectMotionBlurMedium = null; //Field offset: 0x0
		public const int k_CameraAndObjectMotionBlurHigh = null; //Field offset: 0x0

	}

	public const string k_TargetName = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70

	public MotionBlurPostProcessPass(Shader shader) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public static void UpdateMotionBlurMatrices(Material material, Camera camera, XRPass xr) { }

}

