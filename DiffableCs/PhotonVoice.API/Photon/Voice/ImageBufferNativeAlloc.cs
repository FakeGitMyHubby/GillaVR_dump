namespace Photon.Voice;

public class ImageBufferNativeAlloc : ImageBufferNative, T
{
	private ImageBufferNativePool<ImageBufferNativeAlloc> pool; //Field offset: 0x68

	public ImageBufferNativeAlloc(ImageBufferNativePool<ImageBufferNativeAlloc> pool, ImageBufferInfo info) { }

	public override void Dispose() { }

	protected override void Free() { }

}

