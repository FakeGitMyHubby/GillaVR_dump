namespace UnityEngine.Rendering;

public static class RenderPipelineManager
{
	private static bool s_CleanUpPipeline; //Field offset: 0x0
	private static RenderPipelineAsset s_CurrentPipelineAsset; //Field offset: 0x8
	private static RenderPipeline s_CurrentPipeline; //Field offset: 0x10
	private static bool s_PendingRPAssignationToRaise; //Field offset: 0x18
	private static Action<ScriptableRenderContext, List<Camera>> beginContextRendering; //Field offset: 0x20
	private static Action<ScriptableRenderContext, List<Camera>> endContextRendering; //Field offset: 0x28
	private static Action<ScriptableRenderContext, Camera> beginCameraRendering; //Field offset: 0x30
	private static Action<ScriptableRenderContext, Camera> endCameraRendering; //Field offset: 0x38
	private static Action activeRenderPipelineTypeChanged; //Field offset: 0x40
	private static Action<RenderPipelineAsset, RenderPipelineAsset> activeRenderPipelineAssetChanged; //Field offset: 0x48
	private static Action activeRenderPipelineCreated; //Field offset: 0x50
	private static Action activeRenderPipelineDisposed; //Field offset: 0x58
	private static Action<ScriptableRenderContext, Camera[]> beginFrameRendering; //Field offset: 0x60
	private static Action<ScriptableRenderContext, Camera[]> endFrameRendering; //Field offset: 0x68

	public static event Action<ScriptableRenderContext, Camera> beginCameraRendering
	{
		 add { } //Length: 208
		 remove { } //Length: 208
	}

	public static event Action<ScriptableRenderContext, List<Camera>> beginContextRendering
	{
		 add { } //Length: 208
		 remove { } //Length: 208
	}

	public static event Action<ScriptableRenderContext, Camera> endCameraRendering
	{
		 add { } //Length: 208
		 remove { } //Length: 208
	}

	public static event Action<ScriptableRenderContext, List<Camera>> endContextRendering
	{
		 add { } //Length: 208
		 remove { } //Length: 208
	}

	public static RenderPipeline currentPipeline
	{
		 get { } //Length: 72
		private set { } //Length: 136
	}

	public static void add_beginCameraRendering(Action<ScriptableRenderContext, Camera> value) { }

	public static void add_beginContextRendering(Action<ScriptableRenderContext, List<Camera>> value) { }

	public static void add_endCameraRendering(Action<ScriptableRenderContext, Camera> value) { }

	public static void add_endContextRendering(Action<ScriptableRenderContext, List<Camera>> value) { }

	internal static void BeginCameraRendering(ScriptableRenderContext context, Camera camera) { }

	internal static void BeginContextRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	internal static void CleanupRenderPipeline() { }

	private static void DoRenderLoop_Internal(RenderPipelineAsset pipelineAsset, nint loopPtr, object renderRequest) { }

	internal static void EndCameraRendering(ScriptableRenderContext context, Camera camera) { }

	internal static void EndContextRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	public static RenderPipeline get_currentPipeline() { }

	internal static void HandleRenderPipelineChange(RenderPipelineAsset pipelineAsset) { }

	private static void InitializeGlobalRenderPipelineTag() { }

	internal static bool IsCurrentRenderPipelineValid() { }

	private static bool IsPipelineRequireCreation() { }

	private static void OnActiveRenderPipelineAssetChanged(ScriptableObject from, ScriptableObject to, bool raiseTypeChanged) { }

	internal static void RecreateCurrentPipeline(RenderPipelineAsset pipelineAsset) { }

	public static void remove_beginCameraRendering(Action<ScriptableRenderContext, Camera> value) { }

	public static void remove_beginContextRendering(Action<ScriptableRenderContext, List<Camera>> value) { }

	public static void remove_endCameraRendering(Action<ScriptableRenderContext, Camera> value) { }

	public static void remove_endContextRendering(Action<ScriptableRenderContext, List<Camera>> value) { }

	private static void set_currentPipeline(RenderPipeline value) { }

	internal static bool TryPrepareRenderPipeline(RenderPipelineAsset pipelineAsset) { }

}

