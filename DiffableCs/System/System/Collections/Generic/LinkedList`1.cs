namespace System.Collections.Generic;

public class LinkedList`1 : T, IEquatable<T>, T, IEquatable<T>, T, IEquatable<T>, T
{
	private sealed class Enumerator : T, IEquatable<T>, T
	{
		private readonly T[] _array; //Field offset: 0x0
		private T _current; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 124
		}

		public Enumerator(T[] array) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	internal LinkedListNode<TValue> head; //Field offset: 0x0
	internal int count; //Field offset: 0x0
	internal int version; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0
	private SerializationInfo _siInfo; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 8
	}

	public LinkedListNode<TValue> First
	{
		 get { } //Length: 8
	}

	public LinkedListNode<TValue> Last
	{
		 get { } //Length: 24
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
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

	public LinkedList`1() { }

	protected LinkedList`1(SerializationInfo info, StreamingContext context) { }

	public LinkedListNode<TValue> AddAfter(LinkedListNode<TValue> node, TValue value) { }

	public LinkedListNode<TValue> AddFirst(TValue value) { }

	public void AddFirst(LinkedListNode<TValue> node) { }

	public LinkedListNode<TValue> AddLast(TValue value) { }

	public void AddLast(LinkedListNode<TValue> node) { }

	public void Clear() { }

	public bool Contains(TValue value) { }

	public void CopyTo(TValue[] array, int index) { }

	public LinkedListNode<TValue> Find(TValue value) { }

	public int get_Count() { }

	public LinkedListNode<TValue> get_First() { }

	public LinkedListNode<TValue> get_Last() { }

	public Enumerator<TValue> GetEnumerator() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private void InternalInsertNodeBefore(LinkedListNode<TValue> node, LinkedListNode<TValue> newNode) { }

	private void InternalInsertNodeToEmptyList(LinkedListNode<TValue> newNode) { }

	internal void InternalRemoveNode(LinkedListNode<TValue> node) { }

	public virtual void OnDeserialization(object sender) { }

	public bool Remove(TValue value) { }

	public void Remove(LinkedListNode<TValue> node) { }

	public void RemoveFirst() { }

	public void RemoveLast() { }

	private void System.Collections.Generic.ICollection<T>.Add(TValue value) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private IEnumerator<TValue> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	internal void ValidateNewNode(LinkedListNode<TValue> node) { }

	internal void ValidateNode(LinkedListNode<TValue> node) { }

}

