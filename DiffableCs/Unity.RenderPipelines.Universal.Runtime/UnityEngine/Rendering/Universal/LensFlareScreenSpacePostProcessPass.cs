namespace UnityEngine.Rendering.Universal;

internal sealed class LensFlareScreenSpacePostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<LensFlarePassData, UnsafeGraphContext> <>9__8_0; //Field offset: 0x8
		public static Func<Light, Camera, Vector3, float> <>9__9_1; //Field offset: 0x10
		public static Func<Light, Camera, Vector3, float> <>9__9_2; //Field offset: 0x18
		public static BaseRenderFunc<LensFlarePassData, UnsafeGraphContext> <>9__9_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <LensFlareDataDrivenComputeOcclusion>b__8_0(LensFlarePassData data, UnsafeGraphContext ctx) { }

		internal void <RenderLensFlareDataDriven>b__9_0(LensFlarePassData data, UnsafeGraphContext ctx) { }

		internal float <RenderLensFlareDataDriven>b__9_1(Light light, Camera cam, Vector3 wo) { }

		internal float <RenderLensFlareDataDriven>b__9_2(Light light, Camera cam, Vector3 wo) { }

	}

	private class LensFlareScreenSpacePassData
	{
		internal Material material; //Field offset: 0x10
		internal ScreenSpaceLensFlare lensFlareScreenSpace; //Field offset: 0x18
		internal Camera camera; //Field offset: 0x20
		internal TextureHandle streakTmpTexture; //Field offset: 0x28
		internal TextureHandle streakTmpTexture2; //Field offset: 0x38
		internal TextureHandle flareResultTmp; //Field offset: 0x48
		internal TextureHandle flareDestinationBloomTexture; //Field offset: 0x58
		internal TextureHandle flareSourceBloomMipTexture; //Field offset: 0x68
		internal int actualColorWidth; //Field offset: 0x78
		internal int actualColorHeight; //Field offset: 0x7C
		internal int downsample; //Field offset: 0x80

		public LensFlareScreenSpacePassData() { }

	}

	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70
	private int m_ColorBufferWidth; //Field offset: 0x74
	private int m_ColorBufferHeight; //Field offset: 0x78
	private int m_FlareSourceBloomMipIndex; //Field offset: 0x7C

	public LensFlareScreenSpacePostProcessPass(Shader shader) { }

	public override void Dispose() { }

	internal static bool IsActive(VolumeStack volumeStack, ContextContainer frameData) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void Setup(int colorBufferWidth, int colorBufferHeight, int flareSourceBloomMipIndex) { }

}

