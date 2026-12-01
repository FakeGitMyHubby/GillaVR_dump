namespace System.Collections.Generic;

public class Queue`1 : IEnumerable<FaceRebuildData>, T, IEnumerable<IErrorInfoCallback>, T
{
	private sealed class DefaultComparer`1 : IEnumerable<Expression>
	{

		public DefaultComparer`1() { }

		public bool Equals(TKey x, TKey y) { }

		public int GetHashCode(TKey obj) { }

	}

	private TValue[] _array; //Field offset: 0x0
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

	public Queue`1(IEnumerable<TValue> collection) { }

	public void Clear() { }

	public TValue Dequeue() { }

	public void Enqueue(TValue item) { }

	public int get_Count() { }

	public Enumerator<TValue> GetEnumerator() { }

	private void MoveNext(ref int index) { }

	public TValue Peek() { }

	private void SetCapacity(int capacity) { }

	private IEnumerator<TValue> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowForEmptyQueue() { }

	public TValue[] ToArray() { }

	public bool TryDequeue(out TValue result) { }

	public bool TryPeek(out TValue result) { }

}

