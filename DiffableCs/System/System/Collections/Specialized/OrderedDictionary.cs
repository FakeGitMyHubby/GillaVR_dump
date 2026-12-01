namespace System.Collections.Specialized;

public class OrderedDictionary : T, IEquatable<T>, T, IEquatable<T>, T
{
	public class DictionaryNode
	{
		public object key; //Field offset: 0x10
		public object value; //Field offset: 0x18
		public DictionaryNode next; //Field offset: 0x20

		public DictionaryNode() { }

	}

	private class OrderedDictionaryEnumerator : T, IEquatable<T>
	{
		private int _objectReturnType; //Field offset: 0x10
		private IEnumerator _arrayEnumerator; //Field offset: 0x18

		public object Current
		{
			 get { } //Length: 444
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 396
		}

		public object Key
		{
			 get { } //Length: 224
		}

		public object Value
		{
			 get { } //Length: 224
		}

		internal OrderedDictionaryEnumerator(ArrayList array, int objectReturnType) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private ArrayList _objectsArray; //Field offset: 0x10
	private Hashtable _objectsTable; //Field offset: 0x18
	private int _initialCapacity; //Field offset: 0x20
	private IEqualityComparer _comparer; //Field offset: 0x28
	private bool _readOnly; //Field offset: 0x30
	private object _syncRoot; //Field offset: 0x38
	private SerializationInfo _siInfo; //Field offset: 0x40

	public int Count
	{
		 get { } //Length: 36
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public object Item
	{
		 get { } //Length: 44
		 set { } //Length: 380
	}

	public ICollection Keys
	{
		 get { } //Length: 128
	}

	private ArrayList objectsArray
	{
		 get { } //Length: 132
	}

	private Hashtable objectsTable
	{
		 get { } //Length: 140
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 116
	}

	private bool System.Collections.IDictionary.IsFixedSize
	{
		 get { } //Length: 8
	}

	public ICollection Values
	{
		 get { } //Length: 124
	}

	public OrderedDictionary() { }

	public OrderedDictionary(int capacity) { }

	public OrderedDictionary(int capacity, IEqualityComparer comparer) { }

	protected OrderedDictionary(SerializationInfo info, StreamingContext context) { }

	public void Add(object key, object value) { }

	public void Clear() { }

	public bool Contains(object key) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public object get_Item(object key) { }

	public ICollection get_Keys() { }

	private ArrayList get_objectsArray() { }

	private Hashtable get_objectsTable() { }

	public ICollection get_Values() { }

	public virtual IDictionaryEnumerator GetEnumerator() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private int IndexOfKey(object key) { }

	protected virtual void OnDeserialization(object sender) { }

	public void Remove(object key) { }

	public void set_Item(object key, object value) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

}

