namespace Photon.Voice;

public class ImageBufferNativeGCHandleBytes : ImageBufferNative, PlayFabRequestEvent<CancelServerBackfillTicketRequest>
{
	private ImageBufferNativePool<ImageBufferNativeGCHandleBytes> pool; //Field offset: 0x68
	private readonly GCHandle[] planeHandle; //Field offset: 0x70
	private readonly byte[][] planeBytes; //Field offset: 0x78

	public byte[][] PlaneBytes
	{
		 get { } //Length: 8
	}

	public ImageBufferNativeGCHandleBytes(ImageBufferNativePool<ImageBufferNativeGCHandleBytes> pool, ImageBufferInfo info) { }

	public override void Dispose() { }

	protected override void Free() { }

	public byte[][] get_PlaneBytes() { }

}

