namespace Photon.Voice;

public class ArraySegmentPool`1 : IEnumerator<ValueTuple<Ray, Camera, bool>>, T
{
	[CompilerGenerated]
	private sealed class <Frame>d__14 : IEnumerator<KeyValue<TKey, TValue>>, T, IEnumerator<KeyValue<TKey, TValue>>, T, IEnumerator<KeyValue<TKey, TValue>>
	{
		private int <>1__state; //Field offset: 0x0
		private T[] <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private T[] bufT; //Field offset: 0x0
		public T[] <>3__bufT; //Field offset: 0x0
		public FramerResampler<T> <>4__this; //Field offset: 0x0
		private int <bufPos>5__2; //Field offset: 0x0
		private int <bufLen>5__3; //Field offset: 0x0
		private float[] <buf>5__4; //Field offset: 0x0
		private float[] <frame>5__5; //Field offset: 0x0
		private float <deltaK>5__6; //Field offset: 0x0
		private short[] <buf>5__7; //Field offset: 0x0
		private short[] <frame>5__8; //Field offset: 0x0

		private T[] System.Collections.Generic.IEnumerator<T[]>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Frame>d__14(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<T[]> System.Collections.Generic.IEnumerable<T[]>.GetEnumerator() { }

		[DebuggerHidden]
		private T[] System.Collections.Generic.IEnumerator<T[]>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private const int SLOT_0_SIZE_LOG2 = null; //Field offset: 0x0
	private const int MAX_SIZE_LOG2 = null; //Field offset: 0x0
	private ArrayPool<T>[] pools; //Field offset: 0x0
	private int capacity; //Field offset: 0x0
	private string name; //Field offset: 0x0
	private int defaultInfo; //Field offset: 0x0

	public ArraySegmentPool`1(int capacity, string name, int defaultInfo) { }

	public void Dispose() { }

	public bool Free(ArraySegment<T> obj, int info) { }

	public bool Free(ArraySegment<T> obj) { }

	public ArraySegment<T> New() { }

	public ArraySegment<T> New(int info) { }

	private static uint nlz(uint x) { }

	private static int slot(uint x) { }

	public static void test() { }

}

