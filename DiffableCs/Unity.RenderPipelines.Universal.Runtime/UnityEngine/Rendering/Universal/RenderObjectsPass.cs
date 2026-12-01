namespace UnityEngine.Rendering.Universal;

public class RenderObjectsPass : ScriptableRenderPass
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<WriteApvData, ComputeGraphContext> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__3_0(WriteApvData data, ComputeGraphContext ctx) { }

	}

	private class PassData
	{
		internal CustomCameraSettings cameraSettings; //Field offset: 0x10
		internal RenderPassEvent renderPassEvent; //Field offset: 0x18
		internal TextureHandle color; //Field offset: 0x1C
		internal RendererListHandle rendererListHdl; //Field offset: 0x2C
		internal DebugRendererLists debugRendererLists; //Field offset: 0x38
		internal UniversalCameraData cameraData; //Field offset: 0x40
		internal RendererList rendererList; //Field offset: 0x48

		public PassData() { }

	}

	private RenderQueueType renderQueueType; //Field offset: 0x5C
	private FilteringSettings m_FilteringSettings; //Field offset: 0x60
	private CustomCameraSettings m_CameraSettings; //Field offset: 0x80
	private Material <overrideMaterial>k__BackingField; //Field offset: 0x88
	private int <overrideMaterialPassIndex>k__BackingField; //Field offset: 0x90
	private Shader <overrideShader>k__BackingField; //Field offset: 0x98
	private int <overrideShaderPassIndex>k__BackingField; //Field offset: 0xA0
	private List<ShaderTagId> m_ShaderTagIdList; //Field offset: 0xA8
	private PassData m_PassData; //Field offset: 0xB0
	private RenderStateBlock m_RenderStateBlock; //Field offset: 0xB8

	public Material overrideMaterial
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int overrideMaterialPassIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Shader overrideShader
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int overrideShaderPassIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal RenderObjectsPass(URPProfileId profileId, RenderPassEvent renderPassEvent, string[] shaderTags, RenderQueueType renderQueueType, int layerMask, CustomCameraSettings cameraSettings) { }

	public RenderObjectsPass(string profilerTag, RenderPassEvent renderPassEvent, string[] shaderTags, RenderQueueType renderQueueType, int layerMask, CustomCameraSettings cameraSettings) { }

	private static void ExecutePass(PassData passData, RasterCommandBuffer cmd, RendererList rendererList, bool isYFlipped) { }

	public Material get_overrideMaterial() { }

	public int get_overrideMaterialPassIndex() { }

	public Shader get_overrideShader() { }

	public int get_overrideShaderPassIndex() { }

	internal void Init(RenderPassEvent renderPassEvent, string[] shaderTags, RenderQueueType renderQueueType, int layerMask, CustomCameraSettings cameraSettings) { }

	private void InitPassData(UniversalCameraData cameraData, ref PassData passData) { }

	private void InitRendererLists(UniversalRenderingData renderingData, UniversalLightData lightData, ref PassData passData, RenderGraph renderGraph) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void set_overrideMaterial(Material value) { }

	public void set_overrideMaterialPassIndex(int value) { }

	public void set_overrideShader(Shader value) { }

	public void set_overrideShaderPassIndex(int value) { }

	public void SetDepthState(bool writeEnabled, CompareFunction function = null) { }

	public void SetDetphState(bool writeEnabled, CompareFunction function = null) { }

	public void SetStencilState(int reference, CompareFunction compareFunction, StencilOp passOp, StencilOp failOp, StencilOp zFailOp) { }

}

