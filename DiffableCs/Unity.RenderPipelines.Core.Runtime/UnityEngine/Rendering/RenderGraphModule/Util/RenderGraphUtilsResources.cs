namespace UnityEngine.Rendering.RenderGraphModule.Util;

[Category("Resources/Render Graph Helper Function Resources")]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
internal class RenderGraphUtilsResources : T9, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<CopyPassData, RasterGraphContext> <>9__8_0; //Field offset: 0x8
		public static BaseRenderFunc<BlitPassData, UnsafeGraphContext> <>9__14_0; //Field offset: 0x10
		public static BaseRenderFunc<BlitMaterialPassData, UnsafeGraphContext> <>9__20_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <AddBlitPass>b__14_0(BlitPassData data, UnsafeGraphContext context) { }

		internal void <AddBlitPass>b__20_0(BlitMaterialPassData data, UnsafeGraphContext context) { }

		internal void <AddCopyPass>b__8_0(CopyPassData data, RasterGraphContext context) { }

	}

	[HideInInspector]
	[SerializeField]
	private Version m_Version; //Field offset: 0x10
	[ResourcePath("Shaders/CoreCopy.shader", 0)]
	[SerializeField]
	internal Shader m_CoreCopyPS; //Field offset: 0x18

	public Shader coreCopyPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		 get { } //Length: 8
	}

	public RenderGraphUtilsResources() { }

	public Shader get_coreCopyPS() { }

	public void set_coreCopyPS(Shader value) { }

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

