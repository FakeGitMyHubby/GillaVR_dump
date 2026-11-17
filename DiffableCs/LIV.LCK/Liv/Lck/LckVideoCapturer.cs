namespace Liv.Lck;

internal class LckVideoCapturer : T, IComparable<RefreshRate>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LckServiceProvider, ILckCore> <>9__2_0; //Field offset: 0x8
		public static Func<LckServiceProvider, INativeAudioPlayer> <>9__2_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal ILckCore <ConfigureServices>b__2_0(LckServiceProvider provider) { }

		internal INativeAudioPlayer <ConfigureServices>b__2_1(LckServiceProvider provider) { }

	}

	private const string CaptureLoopCoroutineName = null; //Field offset: 0x0
	private readonly ILckVideoTextureProvider _videoTextureProvider; //Field offset: 0x10
	private readonly ILckActiveCameraConfigurer _activeCameraConfigurer; //Field offset: 0x18
	private readonly ILckPreviewer _previewer; //Field offset: 0x20
	private readonly ILckEncoder _encoder; //Field offset: 0x28
	private readonly ILckEventBus _eventBus; //Field offset: 0x30
	private readonly Stopwatch _captureStopwatch; //Field offset: 0x38
	private bool _captureFrame; //Field offset: 0x40
	private double _captureTimeOverflow; //Field offset: 0x48
	private double _targetSecondsPerCapture; //Field offset: 0x50
	[CompilerGenerated]
	private bool <ForceCaptureAllFrames>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsCapturing>k__BackingField; //Field offset: 0x59

	public bool ForceCaptureAllFrames
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsCapturing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Preserve]
	public LckVideoCapturer(ILckVideoTextureProvider videoTextureProvider, ILckActiveCameraConfigurer activeCameraConfigurer, ILckPreviewer previewer, ILckEncoder encoder, ILckOutputConfigurer outputConfigurer, ILckEventBus eventBus) { }

	private bool CaptureCanBeCulled() { }

	[IteratorStateMachine(typeof(<CaptureLoopCoroutine>d__24))]
	private IEnumerator CaptureLoopCoroutine() { }

	public void Dispose() { }

	[CompilerGenerated]
	public bool get_ForceCaptureAllFrames() { }

	[CompilerGenerated]
	public bool get_IsCapturing() { }

	private void HandleCameraFrame(ILckCamera activeCamera) { }

	private void HandleCameraFrame() { }

	public bool HasCurrentFrameBeenCaptured() { }

	private void OnCameraFramerateChanged(CameraFramerateChangedEvent cameraFramerateChangedEvent) { }

	private void PrepareCameraForCapture(ILckCamera camera) { }

	[CompilerGenerated]
	public void set_ForceCaptureAllFrames(bool value) { }

	[CompilerGenerated]
	private void set_IsCapturing(bool value) { }

	private void SetTargetCaptureFramerate(uint targetCaptureFramerate) { }

	public void StartCapturing() { }

	public void StopCapturing() { }

}

