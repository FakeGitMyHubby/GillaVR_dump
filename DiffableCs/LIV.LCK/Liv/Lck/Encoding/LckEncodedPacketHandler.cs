namespace Liv.Lck.Encoding;

internal struct LckEncodedPacketHandler
{
	[CompilerGenerated]
	private readonly ILckCaptureStateProvider <CaptureStateProvider>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly LckEncodedPacketCallback <EncodedPacketCallback>k__BackingField; //Field offset: 0x8

	public ILckCaptureStateProvider CaptureStateProvider
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public LckEncodedPacketCallback EncodedPacketCallback
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 12
	}

	public LckEncodedPacketHandler(ILckCaptureStateProvider captureStateProvider, LckEncodedPacketCallback encodedPacketCallback) { }

	[CompilerGenerated]
	[IsReadOnly]
	public ILckCaptureStateProvider get_CaptureStateProvider() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LckEncodedPacketCallback get_EncodedPacketCallback() { }

}

