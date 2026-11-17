namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ICollectionDebugView`1))]
public class LinkedList`1 : T3, T, T3, T, T3, T, T1
{
	[DefaultMember("Item")]
	public class KeysCollection : TEnumeratorKey, T
	{
		private NameObjectCollectionBase _coll; //Field offset: 0x10

		public int Count
		{
			 get { } //Length: 32
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 164
		}

		internal KeysCollection(NameObjectCollectionBase coll) { }

		internal KeysCollection() { }

		public int get_Count() { }

		public IEnumerator GetEnumerator() { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

	}

	internal LinkedListNode<T> head; //Field offset: 0x0
	internal int count; //Field offset: 0x0
	internal int version; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0
	private SerializationInfo _siInfo; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 8
	}

	public LinkedListNode<T> First
	{
		 get { } //Length: 8
	}

	public LinkedListNode<T> Last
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

	public LinkedListNode<T> AddAfter(LinkedListNode<T> node, T value) { }

	public LinkedListNode<T> AddFirst(T value) { }

	public void AddFirst(LinkedListNode<T> node) { }

	public LinkedListNode<T> AddLast(T value) { }

	public void AddLast(LinkedListNode<T> node) { }

	public void Clear() { }

	public bool Contains(T value) { }

	public void CopyTo(T[] array, int index) { }

	public LinkedListNode<T> Find(T value) { }

	public int get_Count() { }

	public LinkedListNode<T> get_First() { }

	public LinkedListNode<T> get_Last() { }

	public Enumerator<T> GetEnumerator() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private void InternalInsertNodeBefore(LinkedListNode<T> node, LinkedListNode<T> newNode) { }

	private void InternalInsertNodeToEmptyList(LinkedListNode<T> newNode) { }

	internal void InternalRemoveNode(LinkedListNode<T> node) { }

	public virtual void OnDeserialization(object sender) { }

	public bool Remove(T value) { }

	public void Remove(LinkedListNode<T> node) { }

	public void RemoveFirst() { }

	public void RemoveLast() { }

	private void System.Collections.Generic.ICollection<T>.Add(T value) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	internal void ValidateNewNode(LinkedListNode<T> node) { }

	internal void ValidateNode(LinkedListNode<T> node) { }

}

