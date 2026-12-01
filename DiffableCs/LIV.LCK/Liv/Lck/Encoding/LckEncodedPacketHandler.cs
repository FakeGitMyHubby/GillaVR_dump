namespace Liv.Lck.Encoding;

internal struct LckEncodedPacketHandler
{
	private readonly ILckCaptureStateProvider <CaptureStateProvider>k__BackingField; //Field offset: 0x0
	private readonly LckEncodedPacketCallback <EncodedPacketCallback>k__BackingField; //Field offset: 0x8

	public ILckCaptureStateProvider CaptureStateProvider
	{
		 get { } //Length: 8
	}

	public LckEncodedPacketCallback EncodedPacketCallback
	{
		 get { } //Length: 12
	}

	public LckEncodedPacketHandler(ILckCaptureStateProvider captureStateProvider, LckEncodedPacketCallback encodedPacketCallback) { }

	public ILckCaptureStateProvider get_CaptureStateProvider() { }

	public LckEncodedPacketCallback get_EncodedPacketCallback() { }

}

