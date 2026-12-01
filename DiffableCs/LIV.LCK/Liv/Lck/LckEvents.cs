namespace Liv.Lck;

internal class LckEvents
{
	private sealed class <>c__3`2
	{
		public static readonly <>c__3<TEvent, TResult> <>9; //Field offset: 0x0
		public static Func<TEvent, TResult> <>9__3_0; //Field offset: 0x0

		private static <>c__3`2() { }

		public <>c__3`2() { }

		internal TResult <Forward>b__3_0(TEvent evt) { }

	}

	internal struct ActiveCameraChangedEvent : T
	{
		private readonly LckResult<ILckCamera> <CameraResult>k__BackingField; //Field offset: 0x0

		public LckResult<ILckCamera> CameraResult
		{
			 get { } //Length: 8
		}

		public LckResult<ILckCamera> Result
		{
			 get { } //Length: 8
		}

		public ActiveCameraChangedEvent(LckResult<ILckCamera> cameraResult) { }

		public LckResult<ILckCamera> get_CameraResult() { }

		public LckResult<ILckCamera> get_Result() { }

	}

	internal struct ActiveCameraTrackTextureChangedEvent : List<ulong>
	{
		private readonly LckResult<RenderTexture> <CameraTrackTextureResult>k__BackingField; //Field offset: 0x0

		public LckResult<RenderTexture> CameraTrackTextureResult
		{
			 get { } //Length: 8
		}

		public LckResult<RenderTexture> Result
		{
			 get { } //Length: 8
		}

		public ActiveCameraTrackTextureChangedEvent(LckResult<RenderTexture> cameraTrackTextureResult) { }

		public LckResult<RenderTexture> get_CameraTrackTextureResult() { }

		public LckResult<RenderTexture> get_Result() { }

	}

	internal struct CameraFramerateChangedEvent : List<URPProfileId>
	{
		private readonly LckResult<uint> <Result>k__BackingField; //Field offset: 0x0

		public LckResult<uint> Result
		{
			 get { } //Length: 8
		}

		public CameraFramerateChangedEvent(LckResult<uint> result) { }

		public LckResult<uint> get_Result() { }

	}

	internal struct CameraResolutionChangedEvent : T
	{
		private readonly LckResult<CameraResolutionDescriptor> <Result>k__BackingField; //Field offset: 0x0

		public LckResult<CameraResolutionDescriptor> Result
		{
			 get { } //Length: 8
		}

		public CameraResolutionChangedEvent(LckResult<CameraResolutionDescriptor> cameraResult) { }

		public LckResult<CameraResolutionDescriptor> get_Result() { }

	}

	internal struct EchoDisabledEvent : List<UICharInfo>
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0
		private readonly EchoDisableReason <Reason>k__BackingField; //Field offset: 0x8

		public EchoDisableReason Reason
		{
			 get { } //Length: 8
		}

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public EchoDisabledEvent(LckResult result, EchoDisableReason reason = null) { }

		public EchoDisableReason get_Reason() { }

		public LckResult get_Result() { }

	}

	internal struct EchoEnabledEvent : T
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public EchoEnabledEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal struct EchoSavedEvent : List<TypedLobbyInfo>
	{
		private readonly LckResult<RecordingData> <SaveResult>k__BackingField; //Field offset: 0x0

		public LckResult<RecordingData> Result
		{
			 get { } //Length: 8
		}

		public LckResult<RecordingData> SaveResult
		{
			 get { } //Length: 8
		}

		public EchoSavedEvent(LckResult<RecordingData> saveResult) { }

		public LckResult<RecordingData> get_Result() { }

		public LckResult<RecordingData> get_SaveResult() { }

	}

	internal struct EncoderStartedEvent : T
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public EncoderStartedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal struct EncoderStoppedEvent : List<Type>
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public EncoderStoppedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal interface IEventWithResult`1
	{

		public TEvent Result
		{
			 get { } //Length: 0
		}

		public TEvent get_Result() { }

	}

	internal struct LowStorageSpaceDetectedEvent : List<UIVertex>
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public LowStorageSpaceDetectedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal struct PhotoCaptureSavedEvent : T
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public PhotoCaptureSavedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal struct RecordingPausedEvent : List<TypeIdentifier>
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public RecordingPausedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal struct RecordingResumedEvent : T
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public RecordingResumedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal struct RecordingSavedEvent : T
	{
		private readonly LckResult<RecordingData> <SaveResult>k__BackingField; //Field offset: 0x0

		public LckResult<RecordingData> Result
		{
			 get { } //Length: 8
		}

		public LckResult<RecordingData> SaveResult
		{
			 get { } //Length: 8
		}

		public RecordingSavedEvent(LckResult<RecordingData> saveResult) { }

		public LckResult<RecordingData> get_Result() { }

		public LckResult<RecordingData> get_SaveResult() { }

	}

	internal struct RecordingStartedEvent : T
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public RecordingStartedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal struct RecordingStoppedEvent : List<TypeSpec>
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public RecordingStoppedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal struct StreamingStartedEvent : T
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public StreamingStartedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}

	internal struct StreamingStoppedEvent : List<UIRenderer>
	{
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			 get { } //Length: 8
		}

		public StreamingStoppedEvent(LckResult result) { }

		public LckResult get_Result() { }

	}


	public LckEvents() { }

}

