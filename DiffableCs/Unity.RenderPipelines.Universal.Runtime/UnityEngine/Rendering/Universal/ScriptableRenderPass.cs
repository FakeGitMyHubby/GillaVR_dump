namespace UnityEngine.Rendering.Universal;

public abstract class ScriptableRenderPass : KeyValuePair<long, int>
{
	private RenderPassEvent <renderPassEvent>k__BackingField; //Field offset: 0x10
	private bool <requiresIntermediateTexture>k__BackingField; //Field offset: 0x14
	private ProfilingSampler m_ProfingSampler; //Field offset: 0x18
	private string m_PassName; //Field offset: 0x20
	private bool <isBlitRenderPass>k__BackingField; //Field offset: 0x28
	private int <renderPassQueueIndex>k__BackingField; //Field offset: 0x2C
	internal NativeArray<int> m_ColorAttachmentIndices; //Field offset: 0x30
	internal NativeArray<int> m_InputAttachmentIndices; //Field offset: 0x40
	private GraphicsFormat[] <renderTargetFormat>k__BackingField; //Field offset: 0x50
	private ScriptableRenderPassInput m_Input; //Field offset: 0x58

	public ScriptableRenderPassInput input
	{
		 get { } //Length: 8
	}

	internal bool isBlitRenderPass
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected internal string passName
	{
		 get { } //Length: 8
	}

	protected internal ProfilingSampler profilingSampler
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public RenderPassEvent renderPassEvent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int renderPassQueueIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal GraphicsFormat[] renderTargetFormat
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool requiresIntermediateTexture
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ScriptableRenderPass() { }

	public void ConfigureInput(ScriptableRenderPassInput passInput) { }

	public DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, SortingCriteria sortingCriteria) { }

	public DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, ref RenderingData renderingData, SortingCriteria sortingCriteria) { }

	public DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, SortingCriteria sortingCriteria) { }

	public DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria) { }

	public virtual void FrameCleanup(CommandBuffer cmd) { }

	public ScriptableRenderPassInput get_input() { }

	internal bool get_isBlitRenderPass() { }

	protected internal string get_passName() { }

	protected internal ProfilingSampler get_profilingSampler() { }

	public RenderPassEvent get_renderPassEvent() { }

	internal int get_renderPassQueueIndex() { }

	internal GraphicsFormat[] get_renderTargetFormat() { }

	public bool get_requiresIntermediateTexture() { }

	internal static DebugHandler GetActiveDebugHandler(UniversalCameraData cameraData) { }

	internal static int GetRenderPassEventRange(RenderPassEvent renderPassEvent) { }

	public virtual void OnCameraCleanup(CommandBuffer cmd) { }

	public static bool op_GreaterThan(ScriptableRenderPass lhs, ScriptableRenderPass rhs) { }

	public static bool op_LessThan(ScriptableRenderPass lhs, ScriptableRenderPass rhs) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	internal void set_isBlitRenderPass(bool value) { }

	protected internal void set_profilingSampler(ProfilingSampler value) { }

	public void set_renderPassEvent(RenderPassEvent value) { }

	internal void set_renderPassQueueIndex(int value) { }

	internal void set_renderTargetFormat(GraphicsFormat[] value) { }

	public void set_requiresIntermediateTexture(bool value) { }

}

