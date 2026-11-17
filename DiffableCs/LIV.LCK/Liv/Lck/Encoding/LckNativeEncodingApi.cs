namespace Liv.Lck.Encoding;

internal static class LckNativeEncodingApi
{
	[CompilerGenerated]
	private struct <StopEncoderInternal>d__36 : IComparable<SortNode>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckEncoder <>4__this; //Field offset: 0x20
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal struct AudioTrack
	{
		public uint trackIndex; //Field offset: 0x0
		public ulong timestampSamples; //Field offset: 0x4
		public uint dataSize; //Field offset: 0xC
		public nint data; //Field offset: 0x10

	}

	[UnmanagedFunctionPointer(2)]
	public delegate CaptureErrorCallback
	{

		public CaptureErrorCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(CaptureErrorType errorType, string errorMessage, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(CaptureErrorType errorType, string errorMessage) { }

	}

	internal struct FrameSubmission
	{
		public nint encoderContext; //Field offset: 0x0
		public nint textureIDs; //Field offset: 0x8
		public uint textureIDsSize; //Field offset: 0x10
		public ulong videoTimestampMilli; //Field offset: 0x14
		public uint audioTracksSize; //Field offset: 0x1C
		public nint audioTracks; //Field offset: 0x20
		public uint readyFramesSize; //Field offset: 0x28
		public nint readyFrames; //Field offset: 0x2C

	}

	internal struct FrameTexture
	{
		public uint id; //Field offset: 0x0
		public uint trackIndex; //Field offset: 0x4

	}

	internal struct TrackInfo
	{
		public TrackType type; //Field offset: 0x0
		public uint bitrate; //Field offset: 0x4
		public uint width; //Field offset: 0x8
		public uint height; //Field offset: 0xC
		public uint framerate; //Field offset: 0x10
		public uint samplerate; //Field offset: 0x14
		public uint channels; //Field offset: 0x18

	}

	public enum TrackType : uint
	{
		Video = null,
		Audio = null,
		Metadata = null,
	}

	private const string EncodingLib = null; //Field offset: 0x0

	internal static void AddEncoderPacketCallback(nint encoderContext, nint objectPtr, nint functionPtr) { }

	internal static nint AllocateFrameSubmission(FrameSubmission frame, AudioTrack[] audioTracks, bool[] readyFrames) { }

	internal static nint CreateEncoder() { }

	internal static void DestroyEncoder(nint encoderContext) { }

	internal static uint GetAudioTrackFrameSize(nint encoderContext, uint track_index) { }

	internal static nint GetInitResourcesFunction() { }

	internal static nint GetPluginUpdateFunction() { }

	internal static nint GetReleaseResourcesFunction() { }

	internal static nint GetResourceContext(nint encoderContext) { }

	internal static void RemoveEncoderPacketCallback(nint encoderContext, nint objectPtr, nint functionPtr) { }

	internal static void SetAllowBFrames(nint encoderContext, bool allowBFrames) { }

	internal static bool SetCaptureErrorCallback(nint encoderContext, CaptureErrorCallback errorCallback) { }

	internal static void SetEncoderLogLevel(nint encoderContext, uint level) { }

	internal static bool StartEncoder(nint encoderContext, TrackInfo[] tracks, uint tracksCount) { }

	internal static void StopEncoder(nint encoderContext) { }

}

