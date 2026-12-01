namespace Photon.Voice;

public class ImageBufferNativeGCHandleSinglePlane : ImageBufferNative, T
{
	private ImageBufferNativePool<ImageBufferNativeGCHandleSinglePlane> pool; //Field offset: 0x68
	private GCHandle planeHandle; //Field offset: 0x70

	public ImageBufferNativeGCHandleSinglePlane(ImageBufferNativePool<ImageBufferNativeGCHandleSinglePlane> pool, ImageBufferInfo info) { }

	public override void Dispose() { }

	protected override void Free() { }

	public void PinPlane(byte[] plane) { }

}

