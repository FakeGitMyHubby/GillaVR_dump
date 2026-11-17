namespace Liv.Lck.Rendering;

public class LckHeadsetCaptureRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private struct <StartStreamIfNoLivHubChanges>d__76 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamingController <>4__this; //Field offset: 0x20
		private TaskAwaiter<Result<bool>> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class PassData
	{
		public TextureHandle Source; //Field offset: 0x10
		public TextureHandle Destination; //Field offset: 0x20
		public Material Material; //Field offset: 0x30
		public int PassIndex; //Field offset: 0x38

		public PassData() { }

	}

	private const string PassName = null; //Field offset: 0x0
	private const int TextureArrayBlitPassIndex = null; //Field offset: 0x0
	private const int Texture2DBlitPassIndex = null; //Field offset: 0x0
	private static readonly int BlitTextureId; //Field offset: 0x0
	private LckHeadsetCamera _headsetCamera; //Field offset: 0x60
	private Camera _camera; //Field offset: 0x68
	private RTHandle _cachedTargetHandle; //Field offset: 0x70
	private RenderTexture _cachedTargetRT; //Field offset: 0x78

	private static LckHeadsetCaptureRenderPass() { }

	public LckHeadsetCaptureRenderPass() { }

	private static void BeginMonoTargetCopy(CommandBuffer cmd, ref RenderingData renderingData) { }

	public void Dispose() { }

	private static void EndMonoTargetCopy(CommandBuffer cmd, ref RenderingData renderingData) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void Setup(LckHeadsetCamera headsetCamera, Camera camera) { }

}

