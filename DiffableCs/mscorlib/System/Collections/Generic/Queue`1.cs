namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(QueueDebugView`1))]
[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
public class Queue`1 : TSrcValue, T, K, T
{
	private sealed class DefaultComparer`1 : TOut
	{

		public DefaultComparer`1() { }

		public bool Equals(T x, T y) { }

		public int GetHashCode(T obj) { }

	}

	private T[] _array; //Field offset: 0x0
	private int _head; //Field offset: 0x0
	private int _tail; //Field offset: 0x0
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

	public Queue`1() { }

	public Queue`1(int capacity) { }

	public Queue`1(IEnumerable<T> collection) { }

	public void Clear() { }

	public T Dequeue() { }

	public void Enqueue(T item) { }

	public int get_Count() { }

	public Enumerator<T> GetEnumerator() { }

	private void MoveNext(ref int index) { }

	public T Peek() { }

	private void SetCapacity(int capacity) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowForEmptyQueue() { }

	public T[] ToArray() { }

	public bool TryDequeue(out T result) { }

	public bool TryPeek(out T result) { }

}

