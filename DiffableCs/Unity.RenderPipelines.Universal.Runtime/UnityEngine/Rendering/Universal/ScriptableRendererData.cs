namespace UnityEngine.Rendering.Universal;

public abstract class ScriptableRendererData : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__63_0; //Field offset: 0x8
		public static BaseRenderFunc<VFXProcessCameraPassData, UnsafeGraphContext> <>9__65_0; //Field offset: 0x10
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__66_0; //Field offset: 0x18
		public static BaseRenderFunc<BeginXRPassData, UnsafeGraphContext> <>9__72_0; //Field offset: 0x20
		public static BaseRenderFunc<EndXRPassData, RasterGraphContext> <>9__74_0; //Field offset: 0x28
		public static BaseRenderFunc<DummyData, UnsafeGraphContext> <>9__76_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void <BeginRenderGraphXRRendering>b__72_0(BeginXRPassData data, UnsafeGraphContext context) { }

		internal void <EndRenderGraphXRRendering>b__74_0(EndXRPassData data, RasterGraphContext context) { }

		internal void <InitRenderGraphFrame>b__63_0(PassData data, UnsafeGraphContext rgContext) { }

		internal void <ProcessVFXCameraCommand>b__65_0(VFXProcessCameraPassData data, UnsafeGraphContext context) { }

		internal void <SetEditorTarget>b__76_0(DummyData data, UnsafeGraphContext context) { }

		internal void <SetupRenderGraphCameraProperties>b__66_0(PassData data, RasterGraphContext context) { }

	}

	[Obsolete("Moved to UniversalRenderPipelineDebugShaders on GraphicsSettings. #from(2023.3)")]
	[ReloadGroup]
	public sealed class DebugShaderResources
	{
		[Obsolete("Moved to UniversalRenderPipelineDebugShaders on GraphicsSettings. #from(2023.3)")]
		[Reload("Shaders/Debug/DebugReplacement.shader", 1)]
		public Shader debugReplacementPS; //Field offset: 0x10
		[Obsolete("Moved to UniversalRenderPipelineDebugShaders on GraphicsSettings. #from(2023.3)")]
		[Reload("Shaders/Debug/HDRDebugView.shader", 1)]
		public Shader hdrDebugViewPS; //Field offset: 0x18

		public DebugShaderResources() { }

	}

	[Obsolete("Moved to UniversalRenderPipelineDebugShaders on GraphicsSettings. #from(2023.3)")]
	public DebugShaderResources debugShaders; //Field offset: 0x18
	[Obsolete("Probe volume debug resource are now in the ProbeVolumeDebugResources class. #from(2023.3)")]
	public ProbeVolumeResources probeVolumeResources; //Field offset: 0x20
	[CompilerGenerated]
	private bool <isInvalidated>k__BackingField; //Field offset: 0x28
	[SerializeField]
	internal List<ScriptableRendererFeature> m_RendererFeatures; //Field offset: 0x30
	[SerializeField]
	internal List<long> m_RendererFeatureMap; //Field offset: 0x38
	private bool m_StripShadowsOffVariants; //Field offset: 0x40
	private bool m_StripAdditionalLightOffVariants; //Field offset: 0x41

	internal bool isInvalidated
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public List<ScriptableRendererFeature> rendererFeatures
	{
		 get { } //Length: 8
	}

	internal virtual bool stripAdditionalLightOffVariants
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal virtual bool stripShadowsOffVariants
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Obsolete("Native Render Pass is automatically enabled through Render Graph, useNativeRenderPass is not considered anymore. #from(6000.5)")]
	public bool useNativeRenderPass
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	protected ScriptableRendererData() { }

	protected abstract ScriptableRenderer Create() { }

	[CompilerGenerated]
	internal bool get_isInvalidated() { }

	public List<ScriptableRendererFeature> get_rendererFeatures() { }

	internal virtual bool get_stripAdditionalLightOffVariants() { }

	internal virtual bool get_stripShadowsOffVariants() { }

	public bool get_useNativeRenderPass() { }

	internal ScriptableRenderer InternalCreateRenderer() { }

	protected virtual void OnEnable() { }

	protected virtual void OnValidate() { }

	[CompilerGenerated]
	internal void set_isInvalidated(bool value) { }

	internal virtual void set_stripAdditionalLightOffVariants(bool value) { }

	internal virtual void set_stripShadowsOffVariants(bool value) { }

	public void set_useNativeRenderPass(bool value) { }

	public void SetDirty() { }

	public bool TryGetRendererFeature(out T rendererFeature) { }

}

