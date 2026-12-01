namespace System.Collections.Specialized;

public abstract class NameObjectCollectionBase : IEquatable<T>, T, IEquatable<T>, T
{
	internal class NameObjectEntry
	{
		internal string Key; //Field offset: 0x10
		internal object Value; //Field offset: 0x18

		internal NameObjectEntry(string name, object value) { }

	}

	internal class NameObjectKeysEnumerator : T
	{
		private int _pos; //Field offset: 0x10
		private NameObjectCollectionBase _coll; //Field offset: 0x18
		private int _version; //Field offset: 0x20

		public object Current
		{
			 get { } //Length: 160
		}

		internal NameObjectKeysEnumerator(NameObjectCollectionBase coll) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private class OrderedDictionaryKeyValueCollection : T, IEquatable<T>
	{
		private ArrayList _objects; //Field offset: 0x10
		private bool _isKeys; //Field offset: 0x18

		private int System.Collections.ICollection.Count
		{
			 get { } //Length: 32
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 32
		}

		public OrderedDictionaryKeyValueCollection(ArrayList array, bool isKeys) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private int System.Collections.ICollection.get_Count() { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private static StringComparer defaultComparer; //Field offset: 0x0
	private bool _readOnly; //Field offset: 0x10
	private ArrayList _entriesArray; //Field offset: 0x18
	private IEqualityComparer _keyComparer; //Field offset: 0x20
	private Hashtable _entriesTable; //Field offset: 0x28
	private NameObjectEntry _nullKeyEntry; //Field offset: 0x30
	private KeysCollection _keys; //Field offset: 0x38
	private SerializationInfo _serializationInfo; //Field offset: 0x40
	private int _version; //Field offset: 0x48
	private object _syncRoot; //Field offset: 0x50

	public virtual int Count
	{
		 get { } //Length: 32
	}

	protected bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public virtual KeysCollection Keys
	{
		 get { } //Length: 132
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 116
	}

	private static NameObjectCollectionBase() { }

	protected NameObjectCollectionBase(SerializationInfo info, StreamingContext context) { }

	internal NameObjectCollectionBase(DBNull dummy) { }

	protected NameObjectCollectionBase() { }

	protected NameObjectCollectionBase(int capacity, IEqualityComparer equalityComparer) { }

	protected NameObjectCollectionBase(IEqualityComparer equalityComparer) { }

	protected NameObjectCollectionBase(int capacity) { }

	protected void BaseAdd(string name, object value) { }

	protected void BaseClear() { }

	protected object BaseGet(int index) { }

	protected object BaseGet(string name) { }

	protected string[] BaseGetAllKeys() { }

	protected string BaseGetKey(int index) { }

	protected bool BaseHasKeys() { }

	protected void BaseRemove(string name) { }

	protected void BaseSet(string name, object value) { }

	private NameObjectEntry FindEntry(string key) { }

	public virtual int get_Count() { }

	protected bool get_IsReadOnly() { }

	public virtual KeysCollection get_Keys() { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public virtual void OnDeserialization(object sender) { }

	private void Reset(int capacity) { }

	private void Reset() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

}

