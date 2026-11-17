namespace Photon.Voice;

public class FramerResampler`1
{
	[CompilerGenerated]
	private sealed class <Frame>d__4 : T, IEnumerator<KeyValue<TKey, TValue>>, T, IEnumerator<KeyValue<TKey, TValue>>, T
	{
		private int <>1__state; //Field offset: 0x0
		private T[] <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public Framer<T> <>4__this; //Field offset: 0x0
		private T[] buf; //Field offset: 0x0
		public T[] <>3__buf; //Field offset: 0x0
		private int <bufPos>5__2; //Field offset: 0x0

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
		public <Frame>d__4(int <>1__state) { }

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

	protected bool TisFloat; //Field offset: 0x0
	protected bool interpolate; //Field offset: 0x0
	protected int channels; //Field offset: 0x0
	protected int resampleNum; //Field offset: 0x0
	protected int resampleDen; //Field offset: 0x0
	protected float resampleRatioInv; //Field offset: 0x0
	protected int delta; //Field offset: 0x0
	private T inSampleCh1; //Field offset: 0x0
	private T inSampleCh2; //Field offset: 0x0
	private float inSampleCh1Interp; //Field offset: 0x0
	private float inSampleCh2Interp; //Field offset: 0x0
	private float inSampleCh1InterpChange; //Field offset: 0x0
	private float inSampleCh2InterpChange; //Field offset: 0x0

	public FramerResampler`1(int frameSize, int channels, int resampleNum, int resampleDen, bool interpolate) { }

	[IteratorStateMachine(typeof(<Frame>d__14))]
	public override IEnumerable<T[]> Frame(T[] bufT) { }

}

