namespace UnityEngine.Rendering;

public abstract class RenderPipeline
{
	public struct <shaderPassNames>e__FixedBuffer
	{
		public int FixedElementField; //Field offset: 0x0

	}

	private bool <disposed>k__BackingField; //Field offset: 0x10

	public virtual RenderPipelineGlobalSettings defaultSettings
	{
		 get { } //Length: 8
	}

	public bool disposed
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	protected RenderPipeline() { }

	protected static void BeginCameraRendering(ScriptableRenderContext context, Camera camera) { }

	protected static void BeginContextRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	protected virtual void Dispose(bool disposing) { }

	internal void Dispose() { }

	protected static void EndCameraRendering(ScriptableRenderContext context, Camera camera) { }

	protected static void EndContextRendering(ScriptableRenderContext context, List<Camera> cameras) { }

	public virtual RenderPipelineGlobalSettings get_defaultSettings() { }

	public bool get_disposed() { }

	internal void InternalProcessRenderRequests(ScriptableRenderContext context, Camera camera, RequestData renderRequest) { }

	internal void InternalRender(ScriptableRenderContext context, List<Camera> cameras) { }

	protected internal virtual bool IsRenderRequestSupported(Camera camera, T data) { }

	protected virtual void ProcessRenderRequests(ScriptableRenderContext context, Camera camera, T renderRequest) { }

	protected virtual void Render(ScriptableRenderContext context, List<Camera> cameras) { }

	protected virtual void Render(ScriptableRenderContext context, Camera[] cameras) { }

	private void set_disposed(bool value) { }

	public static void SubmitRenderRequest(Camera camera, RequestData data) { }

	public static bool SupportsRenderRequest(Camera camera, RequestData data) { }

}

