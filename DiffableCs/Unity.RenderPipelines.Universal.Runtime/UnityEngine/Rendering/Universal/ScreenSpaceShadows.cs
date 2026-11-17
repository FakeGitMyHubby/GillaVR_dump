namespace UnityEngine.Rendering.Universal;

[DisallowMultipleRendererFeature("Screen Space Shadows")]
[SupportedOnRenderer(typeof(UniversalRendererData))]
[Tooltip("Screen Space Shadows")]
internal class ScreenSpaceShadows : ScriptableRendererFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__3_0(PassData data, RasterGraphContext rgContext) { }

	}

	private class ScreenSpaceShadowsPass : ScriptableRenderPass
	{
		internal enum BlurQualityOptions : int
		{
			High = null,
			Medium = null,
			Low = null,
		}

		private class PassData
		{
			internal TextureHandle target; //Field offset: 0x10
			internal TextureHandle cameraDepthTexture; //Field offset: 0x20
			internal TextureHandle activeTarget; //Field offset: 0x30
			internal Material material; //Field offset: 0x40
			internal UniversalCameraData cameraData; //Field offset: 0x48

			public PassData() { }

		}

		private Material m_Material; //Field offset: 0x60
		private ScreenSpaceShadowsSettings m_CurrentSettings; //Field offset: 0x68
		private int m_ScreenSpaceShadowmapTextureID; //Field offset: 0x70

		internal ScreenSpaceShadowsPass() { }

		private static void ExecutePass(UnsafeGraphContext rgContext, PassData data) { }

		private void InitPassData(ref PassData passData, in TextureHandle cameraDepthTexture, in TextureHandle activeTarget, UniversalCameraData cameraData) { }

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

		internal bool Setup(ScreenSpaceShadowsSettings featureSettings, Material material) { }

	}

	private const string k_ShaderName = null; //Field offset: 0x0
	[HideInInspector]
	[SerializeField]
	private Shader m_Shader; //Field offset: 0x28
	[SerializeField]
	private ScreenSpaceShadowsSettings m_Settings; //Field offset: 0x30
	private Material m_Material; //Field offset: 0x38
	private ScreenSpaceShadowsPass m_SSShadowsPass; //Field offset: 0x40
	private ScreenSpaceShadowsPostPass m_SSShadowsPostPass; //Field offset: 0x48

	public ScreenSpaceShadows() { }

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public override void Create() { }

	protected override void Dispose(bool disposing) { }

	private bool LoadMaterial() { }

}

