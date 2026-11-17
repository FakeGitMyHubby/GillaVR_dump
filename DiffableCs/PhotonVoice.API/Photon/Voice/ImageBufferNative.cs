namespace Photon.Voice;

public class ImageBufferNative
{
	[DefaultMember("Item")]
	public struct StrideSet
	{
		private int stride0; //Field offset: 0x0
		private int stride1; //Field offset: 0x4
		private int stride2; //Field offset: 0x8
		private int stride3; //Field offset: 0xC
		[CompilerGenerated]
		private int <Length>k__BackingField; //Field offset: 0x10

		public int Item
		{
			 get { } //Length: 72
			 set { } //Length: 64
		}

		public int Length
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public StrideSet(int length, int s0 = null, int s1 = null, int s2 = null, int s3 = null) { }

		public int get_Item(int key) { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_Length() { }

		public void set_Item(int key, int value) { }

		[CompilerGenerated]
		private void set_Length(int value) { }

	}

	public ImageBufferInfo Info; //Field offset: 0x10
	public PlaneSet Planes; //Field offset: 0x38
	private int refCnt; //Field offset: 0x60

	public ImageBufferNative(ImageBufferInfo info) { }

	public ImageBufferNative(nint buf, int width, int height, int stride, ImageFormat imageFormat) { }

	public virtual void Dispose() { }

	protected virtual void Free() { }

	public void Release() { }

	protected virtual void Reset() { }

	public void Retain() { }

	public void Retain(int times) { }

}

