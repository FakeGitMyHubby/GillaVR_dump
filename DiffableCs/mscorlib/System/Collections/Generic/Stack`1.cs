namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(StackDebugView`1))]
[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
public class Stack`1 : T, TGlobalRenderPipelineSettings, T, R
{
	public struct Enumerator : T, TResult, T
	{
		private readonly Queue<T> _q; //Field offset: 0x0
		private readonly int _version; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private T _currentElement; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 60
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		internal Enumerator(Queue<T> q) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void ThrowEnumerationNotStartedOrEnded() { }

	}

	private T[] _array; //Field offset: 0x0
	private int _size; //Field offset: 0x0
	private int _version; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 8
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 112
	}

	public Stack`1() { }

	public Stack`1(int capacity) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public int get_Count() { }

	public Enumerator<T> GetEnumerator() { }

	public T Peek() { }

	public T Pop() { }

	public void Push(T item) { }

	private void PushWithResize(T item) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowForEmptyStack() { }

	public T[] ToArray() { }

	public bool TryPop(out T result) { }

}

