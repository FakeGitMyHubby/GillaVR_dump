namespace UnityEngine.ProBuilder.Poly2Tri;

[DefaultMember("Item")]
internal struct FixedBitArray3 : T, IEquatable<T>
{
	[CompilerGenerated]
	private sealed class <Enumerate>d__10 : T, IEquatable<T>, T, IEquatable<T>, T
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public FixedArray3<T> <>4__this; //Field offset: 0x0
		public FixedArray3<T> <>3__<>4__this; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<T>.Current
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
		public <Enumerate>d__10(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[DebuggerHidden]
		private T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public bool _0; //Field offset: 0x0
	public bool _1; //Field offset: 0x1
	public bool _2; //Field offset: 0x2

	public bool Item
	{
		 get { } //Length: 96
		 set { } //Length: 100
	}

	public void Clear() { }

	public void Clear(bool value) { }

	public bool Contains(bool value) { }

	[IteratorStateMachine(typeof(<Enumerate>d__10))]
	private IEnumerable<bool> Enumerate() { }

	public bool get_Item(int index) { }

	public IEnumerator<bool> GetEnumerator() { }

	public int IndexOf(bool value) { }

	public void set_Item(int index, bool value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

