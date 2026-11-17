namespace Photon.Voice;

public class ImageBufferNativePool`1
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public Queue<ArraySegment<T>> test; //Field offset: 0x0
		public ObjectFactory<ArraySegment<T>, int> bufferFactory; //Field offset: 0x0
		public ThreadStart <>9__0; //Field offset: 0x0
		public ThreadStart <>9__1; //Field offset: 0x0

		public <>c__DisplayClass14_0() { }

		internal void <test>b__0() { }

		internal void <test>b__1() { }

	}

	private Factory<T> factory; //Field offset: 0x0

	public ImageBufferNativePool`1(int capacity, Factory<T> factory, string name, ImageBufferInfo info) { }

	protected override T createObject(ImageBufferInfo info) { }

	protected override void destroyObject(T obj) { }

	protected override bool infosMatch(ImageBufferInfo i0, ImageBufferInfo i1) { }

}

