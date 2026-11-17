namespace Liv.Lck;

internal class LckPhotoCapture : T, IComparable<Guid>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public Task task; //Field offset: 0x10
		public LckPhotoCapture <>4__this; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		internal bool <CopyImageToGalleryWhenReady>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_1
	{
		public bool success; //Field offset: 0x10
		public string path; //Field offset: 0x18
		public LckPhotoCapture <>4__this; //Field offset: 0x20

		public <>c__DisplayClass17_1() { }

		internal void <CopyImageToGalleryWhenReady>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public NativeArray<byte> narray; //Field offset: 0x10
		public ImageFileFormat fileFormat; //Field offset: 0x20
		public GraphicsFormat renderTextureGraphicsFormat; //Field offset: 0x24
		public int width; //Field offset: 0x28
		public int height; //Field offset: 0x2C
		public string filePath; //Field offset: 0x30
		public Action<LckResult> onCaptureComplete; //Field offset: 0x38
		public Action <>9__3; //Field offset: 0x40
		public Action <>9__4; //Field offset: 0x48
		public Action <>9__1; //Field offset: 0x50
		public Action <>9__2; //Field offset: 0x58

		public <>c__DisplayClass19_0() { }

		internal void <SaveRenderTextureToFile>b__0(AsyncGPUReadbackRequest request) { }

		internal void <SaveRenderTextureToFile>b__1() { }

		internal void <SaveRenderTextureToFile>b__2() { }

		internal void <SaveRenderTextureToFile>b__3() { }

		internal void <SaveRenderTextureToFile>b__4() { }

	}

	public delegate LckApplicationLifecycleEventDelegate
	{

		public LckApplicationLifecycleEventDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ApplicationLifecycleEventType applicationLifecycleEventType, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(ApplicationLifecycleEventType applicationLifecycleEventType) { }

	}

	private static readonly string[] ImageFileFormatStrings; //Field offset: 0x0
	private static readonly ProfilerMarker _copyOutputFileToNativeGalleryProfileMarker; //Field offset: 0x8
	private static readonly ProfilerMarker _captureProfileMarker; //Field offset: 0x10
	private static readonly ProfilerMarker _asyncCallbackProfileMarker; //Field offset: 0x18
	private readonly ILckVideoTextureProvider _videoTextureProvider; //Field offset: 0x10
	private readonly ILckEventBus _eventBus; //Field offset: 0x18
	private readonly ILckTelemetryClient _telemetryClient; //Field offset: 0x20
	private RenderTexture _renderTexture; //Field offset: 0x28
	private StringBuilder _imageFilePathBuilder; //Field offset: 0x30
	private Queue<Action> _captureQueue; //Field offset: 0x38
	private bool _isCapturing; //Field offset: 0x40
	private WaitForSecondsRealtime _copyPhotoSpinWait; //Field offset: 0x48

	private static LckPhotoCapture() { }

	[Preserve]
	public LckPhotoCapture(ILckVideoTextureProvider videoTextureProvider, ILckEventBus eventBus, ILckTelemetryClient telemetryClient) { }

	[CompilerGenerated]
	private void <Capture>b__13_0() { }

	[CompilerGenerated]
	private void <CopyImageToGalleryWhenReady>b__17_0(bool success, string path) { }

	public LckResult Capture() { }

	[IteratorStateMachine(typeof(<CopyImageToGalleryWhenReady>d__17))]
	private IEnumerator CopyImageToGalleryWhenReady() { }

	public void Dispose() { }

	private static void FillAlphaChannel(NativeArray<byte> narray) { }

	private void OnCameraTrackTextureChanged(ActiveCameraTrackTextureChangedEvent activeCameraTrackTextureChangedEvent) { }

	private void OnCaptureComplete(LckResult result) { }

	private void ProcessQueue() { }

	private void SaveRenderTextureToFile(string filePath, ImageFileFormat fileFormat, Action<LckResult> onCaptureComplete) { }

	public void SetRenderTexture(RenderTexture renderTexture) { }

}

