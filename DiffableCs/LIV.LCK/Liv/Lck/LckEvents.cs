namespace Liv.Lck;

internal class LckEvents
{
	[CompilerGenerated]
	private sealed class <>c__3`2
	{
		public static readonly <>c__3<TEvent, TResult> <>9; //Field offset: 0x0
		public static Func<TEvent, TResult> <>9__3_0; //Field offset: 0x0

		private static <>c__3`2() { }

		public <>c__3`2() { }

		internal TResult <Forward>b__3_0(TEvent evt) { }

	}

	internal struct ActiveCameraChangedEvent : IComparable<FixedString64Bytes>
	{
		[CompilerGenerated]
		private readonly LckResult<ILckCamera> <CameraResult>k__BackingField; //Field offset: 0x0

		public LckResult<ILckCamera> CameraResult
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public LckResult<ILckCamera> Result
		{
			 get { } //Length: 8
		}

		public ActiveCameraChangedEvent(LckResult<ILckCamera> cameraResult) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult<ILckCamera> get_CameraResult() { }

		public LckResult<ILckCamera> get_Result() { }

	}

	internal struct ActiveCameraTrackTextureChangedEvent : T
	{
		[CompilerGenerated]
		private readonly LckResult<RenderTexture> <CameraTrackTextureResult>k__BackingField; //Field offset: 0x0

		public LckResult<RenderTexture> CameraTrackTextureResult
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public LckResult<RenderTexture> Result
		{
			 get { } //Length: 8
		}

		public ActiveCameraTrackTextureChangedEvent(LckResult<RenderTexture> cameraTrackTextureResult) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult<RenderTexture> get_CameraTrackTextureResult() { }

		public LckResult<RenderTexture> get_Result() { }

	}

	internal struct CameraFramerateChangedEvent : T
	{
		[CompilerGenerated]
		private readonly LckResult<uint> <Result>k__BackingField; //Field offset: 0x0

		public LckResult<uint> Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public CameraFramerateChangedEvent(LckResult<uint> result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult<uint> get_Result() { }

	}

	internal struct CameraResolutionChangedEvent : IComparable<GPUComponentHandle>
	{
		[CompilerGenerated]
		private readonly LckResult<CameraResolutionDescriptor> <Result>k__BackingField; //Field offset: 0x0

		public LckResult<CameraResolutionDescriptor> Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public CameraResolutionChangedEvent(LckResult<CameraResolutionDescriptor> cameraResult) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult<CameraResolutionDescriptor> get_Result() { }

	}

	internal struct EchoDisabledEvent : T
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly EchoDisableReason <Reason>k__BackingField; //Field offset: 0x8

		public EchoDisableReason Reason
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public EchoDisabledEvent(LckResult result, EchoDisableReason reason = null) { }

		[CompilerGenerated]
		[IsReadOnly]
		public EchoDisableReason get_Reason() { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct EchoEnabledEvent : IComparable<FixedString32Bytes>
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public EchoEnabledEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct EchoSavedEvent : T
	{
		[CompilerGenerated]
		private readonly LckResult<RecordingData> <SaveResult>k__BackingField; //Field offset: 0x0

		public LckResult<RecordingData> Result
		{
			 get { } //Length: 8
		}

		public LckResult<RecordingData> SaveResult
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public EchoSavedEvent(LckResult<RecordingData> saveResult) { }

		public LckResult<RecordingData> get_Result() { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult<RecordingData> get_SaveResult() { }

	}

	internal struct EncoderStartedEvent : IComparable<DiscreteTime>
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public EncoderStartedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct EncoderStoppedEvent : T
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public EncoderStoppedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal interface IEventWithResult`1
	{

		public TResult Result
		{
			 get { } //Length: 0
		}

		public TResult get_Result() { }

	}

	internal struct LowStorageSpaceDetectedEvent : T
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public LowStorageSpaceDetectedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct PhotoCaptureSavedEvent : IComparable<FixedString512Bytes>
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public PhotoCaptureSavedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct RecordingPausedEvent : T
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public RecordingPausedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct RecordingResumedEvent : IComparable<EntityId>
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public RecordingResumedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct RecordingSavedEvent : IComparable<FixedString128Bytes>
	{
		[CompilerGenerated]
		private readonly LckResult<RecordingData> <SaveResult>k__BackingField; //Field offset: 0x0

		public LckResult<RecordingData> Result
		{
			 get { } //Length: 8
		}

		public LckResult<RecordingData> SaveResult
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public RecordingSavedEvent(LckResult<RecordingData> saveResult) { }

		public LckResult<RecordingData> get_Result() { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult<RecordingData> get_SaveResult() { }

	}

	internal struct RecordingStartedEvent : IComparable<double>
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public RecordingStartedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct RecordingStoppedEvent : T
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public RecordingStoppedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct StreamingStartedEvent : IComparable<FixedString4096Bytes>
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public StreamingStartedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}

	internal struct StreamingStoppedEvent : T
	{
		[CompilerGenerated]
		private readonly LckResult <Result>k__BackingField; //Field offset: 0x0

		public LckResult Result
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public StreamingStoppedEvent(LckResult result) { }

		[CompilerGenerated]
		[IsReadOnly]
		public LckResult get_Result() { }

	}


	public LckEvents() { }

}

