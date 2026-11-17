namespace Liv.Lck;

internal class LckEncodeLooper : IComparable<NCommand>, T, IComparable<NativeText>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public string fullTypeName; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal bool <TypeExists>b__0(Assembly assembly) { }

	}

	private const float MinVideoTimeIncrement = null; //Field offset: 0x0
	private const float TrackTimestampDifferenceTolerance = null; //Field offset: 0x0
	private const int EncodingWarmupFrames = null; //Field offset: 0x0
	private const string EncodingWarmupCoroutineName = null; //Field offset: 0x0
	private readonly ILckEncoder _encoder; //Field offset: 0x10
	private readonly ILckOutputConfigurer _outputConfigurer; //Field offset: 0x18
	private readonly ILckAudioMixer _audioMixer; //Field offset: 0x20
	private readonly ILckVideoCapturer _videoCapturer; //Field offset: 0x28
	private readonly ILckEventBus _eventBus; //Field offset: 0x30
	private readonly ILckTelemetryClient _telemetryClient; //Field offset: 0x38
	private float _pausedForTime; //Field offset: 0x40
	private float _videoTime; //Field offset: 0x44
	private float _prevVideoTime; //Field offset: 0x48
	private bool _disposed; //Field offset: 0x4C

	[Preserve]
	public LckEncodeLooper(ILckEncoder encoder, ILckOutputConfigurer outputConfigurer, ILckAudioMixer audioMixer, ILckVideoCapturer videoCapturer, ILckEventBus eventBus, ILckTelemetryClient telemetryClient) { }

	private float CalculateAudioTime() { }

	public void Dispose() { }

	public void EarlyUpdate() { }

	private static void EnsureTrackTimeAlignment(ref float videoTime, float audioTime, float prevVideoTime) { }

	private void HandleEncodeFrameError(string errorMessage) { }

	private bool IsAudioDataValid(AudioBuffer audioData) { }

	private void OnEncoderStarted(EncoderStartedEvent encoderStartedEvent) { }

	[IteratorStateMachine(typeof(<StartEncodingAfterWarmupFrames>d__21))]
	private IEnumerator StartEncodingAfterWarmupFrames(int warmupFrameCount) { }

	private void StartEncodingFrames() { }

	private void UnregisterEncodeFrameEarlyUpdate() { }

}

