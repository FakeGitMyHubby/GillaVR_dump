namespace Photon.Voice;

public class Framer`1
{
	public delegate OutputDelegate
	{

		public OutputDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ref FrameBuffer buf, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref FrameBuffer buf, IAsyncResult result) { }

		public virtual void Invoke(ref FrameBuffer buf) { }

	}

	protected T[] frame; //Field offset: 0x0
	protected int sizeofT; //Field offset: 0x0
	protected int framePos; //Field offset: 0x0

	public Framer`1(int frameSize) { }

	[IteratorStateMachine(typeof(<Frame>d__4))]
	public virtual IEnumerable<T[]> Frame(T[] buf) { }

}

