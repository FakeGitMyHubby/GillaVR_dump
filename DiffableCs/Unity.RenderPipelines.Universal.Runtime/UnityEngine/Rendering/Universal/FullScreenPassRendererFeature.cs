namespace UnityEngine.Rendering.Universal;

[MovedFrom(null)]
public class FullScreenPassRendererFeature : ScriptableRendererFeature, AlignOfHelper<PassFragmentData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<MainPassData, RasterGraphContext> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <AddFullscreenRenderPassInputPass>b__9_0(MainPassData data, RasterGraphContext rgContext) { }

	}

	internal class FullScreenRenderPass : ScriptableRenderPass
	{
		private class MainPassData
		{
			internal Material material; //Field offset: 0x10
			internal int passIndex; //Field offset: 0x18
			internal TextureHandle source; //Field offset: 0x1C
			internal TextureHandle destination; //Field offset: 0x2C

			public MainPassData() { }

		}

		private static class ShaderProperties
		{
			public static readonly int BoxMin; //Field offset: 0x0
			public static readonly int BoxMax; //Field offset: 0x4
			public static readonly int ProbePosition; //Field offset: 0x8
			public static readonly int MipScaleOffset; //Field offset: 0xC
			public static readonly int Count; //Field offset: 0x10
			public static readonly int Atlas; //Field offset: 0x14
			public static readonly int Rotation; //Field offset: 0x18

			private static ShaderProperties() { }

		}

		private static MaterialPropertyBlock s_SharedPropertyBlock; //Field offset: 0x0
		private Material m_Material; //Field offset: 0x60
		private int m_PassIndex; //Field offset: 0x68
		private bool m_FetchActiveColor; //Field offset: 0x6C
		private bool m_BindDepthStencilAttachment; //Field offset: 0x6D

		private static FullScreenRenderPass() { }

		public FullScreenRenderPass(string passName) { }

		private void AddFullscreenRenderPassInputPass(RenderGraph renderGraph, UniversalResourceData resourcesData, UniversalCameraData cameraData, in TextureHandle source, in TextureHandle destination) { }

		private static void ExecuteMainPass(RasterCommandBuffer cmd, RTHandle sourceTexture, Material material, int passIndex, Vector4 blitScaleBias) { }

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

		public void SetupMembers(Material material, int passIndex, bool fetchActiveColor, bool bindDepthStencilAttachment) { }

	}

	public enum InjectionPoint : int
	{
		BeforeRenderingTransparents = null,
		BeforeRenderingPostProcessing = null,
		AfterRenderingPostProcessing = null,
	}

	public InjectionPoint injectionPoint; //Field offset: 0x28
	public bool fetchColorBuffer; //Field offset: 0x2C
	public ScriptableRenderPassInput requirements; //Field offset: 0x30
	public Material passMaterial; //Field offset: 0x38
	public int passIndex; //Field offset: 0x40
	public bool bindDepthStencilAttachment; //Field offset: 0x44
	private FullScreenRenderPass m_FullScreenPass; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private Version m_Version; //Field offset: 0x50

	public FullScreenPassRendererFeature() { }

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public override void Create() { }

	internal bool IsCompatibleWithTileOnlyMode() { }

	internal override bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out Event atEvent, out MaskSize maskSize) { }

	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private void UpgradeIfNeeded() { }

}

