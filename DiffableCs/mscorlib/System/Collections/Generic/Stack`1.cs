namespace System.Collections.Generic;

public class Stack`1 : T, IEnumerable<ILobbyCallbacks>, T, IEnumerable<IThreadPoolWorkItem>
{
	public struct Enumerator : T, IEnumerable<Face>, T
	{
		private readonly Queue<TKey> _q; //Field offset: 0x0
		private readonly int _version; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private TKey _currentElement; //Field offset: 0x0

		public TKey Current
		{
			 get { } //Length: 60
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		internal Enumerator(Queue<TKey> q) { }

		public void Dispose() { }

		public TKey get_Current() { }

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

