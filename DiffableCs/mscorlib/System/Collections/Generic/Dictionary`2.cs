namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
public class Dictionary`2 : T, T, T, T, TKey, T, T, T, T, T
{
	private struct Entry
	{
		public int hashCode; //Field offset: 0x0
		public int next; //Field offset: 0x0
		public TKey key; //Field offset: 0x0
		public TValue value; //Field offset: 0x0

	}

	public struct Enumerator : T, T, T
	{
		private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private TValue _currentValue; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 64
		}

		internal Enumerator(Dictionary<TKey, TValue> dictionary) { }

		public void Dispose() { }

		public TValue get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	public struct Enumerator : TWebSocketReceiveResultGetter, T, T, T
	{
		private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private KeyValuePair<TKey, TValue> _current; //Field offset: 0x0
		private int _getEnumeratorRetType; //Field offset: 0x0

		public KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 20
		}

		private DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			 get { } //Length: 200
		}

		private object System.Collections.IDictionaryEnumerator.Key
		{
			 get { } //Length: 144
		}

		private object System.Collections.IDictionaryEnumerator.Value
		{
			 get { } //Length: 96
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 416
		}

		internal Enumerator(Dictionary<TKey, TValue> dictionary, int getEnumeratorRetType) { }

		public void Dispose() { }

		public KeyValuePair<TKey, TValue> get_Current() { }

		public bool MoveNext() { }

		private DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }

		private object System.Collections.IDictionaryEnumerator.get_Key() { }

		private object System.Collections.IDictionaryEnumerator.get_Value() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView`2))]
	public sealed class KeyCollection : T, T, T, T, T
	{
		[DebuggerDisplay("Count = {Count}")]
		[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
		public sealed class ValueCollection : T, T, T, T, T
		{
			private readonly ICollection<TValue> _collection; //Field offset: 0x0
			private object _syncRoot; //Field offset: 0x0

			public int Count
			{
				 get { } //Length: 140
			}

			private bool System.Collections.Generic.ICollection<TValue>.IsReadOnly
			{
				 get { } //Length: 8
			}

			private bool System.Collections.ICollection.IsSynchronized
			{
				 get { } //Length: 8
			}

			private object System.Collections.ICollection.SyncRoot
			{
				 get { } //Length: 268
			}

			internal ValueCollection(ICollection<TValue> collection) { }

			internal ValueCollection() { }

			public void CopyTo(TValue[] array, int arrayIndex) { }

			public int get_Count() { }

			public IEnumerator<TValue> GetEnumerator() { }

			private void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

			private void System.Collections.Generic.ICollection<TValue>.Clear() { }

			private bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

			private bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

			private bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

			private void System.Collections.ICollection.CopyTo(Array array, int index) { }

			private bool System.Collections.ICollection.get_IsSynchronized() { }

			private object System.Collections.ICollection.get_SyncRoot() { }

			private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		}

		private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 32
		}

		private bool System.Collections.Generic.ICollection<TKey>.IsReadOnly
		{
			 get { } //Length: 8
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 164
		}

		public KeyCollection(Dictionary<TKey, TValue> dictionary) { }

		public void CopyTo(TKey[] array, int index) { }

		public int get_Count() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		private void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }

		private void System.Collections.Generic.ICollection<TKey>.Clear() { }

		private bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }

		private bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }

		private IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private int[] _buckets; //Field offset: 0x0
	private Entry<TKey, TValue>[] _entries; //Field offset: 0x0
	private int _count; //Field offset: 0x0
	private int _freeList; //Field offset: 0x0
	private int _freeCount; //Field offset: 0x0
	private int _version; //Field offset: 0x0
	private IEqualityComparer<TKey> _comparer; //Field offset: 0x0
	private KeyCollection<TKey, TValue> _keys; //Field offset: 0x0
	private ValueCollection<TKey, TValue> _values; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0

	public IEqualityComparer<TKey> Comparer
	{
		 get { } //Length: 28
	}

	public int Count
	{
		 get { } //Length: 16
	}

	public TValue Item
	{
		 get { } //Length: 152
		 set { } //Length: 20
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 100
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		 get { } //Length: 8
	}

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 100
	}

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 100
	}

	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 100
	}

	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 100
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 112
	}

	private bool System.Collections.IDictionary.IsFixedSize
	{
		 get { } //Length: 8
	}

	private bool System.Collections.IDictionary.IsReadOnly
	{
		 get { } //Length: 8
	}

	private object System.Collections.IDictionary.Item
	{
		 get { } //Length: 200
		 set { } //Length: 668
	}

	private ICollection System.Collections.IDictionary.Keys
	{
		 get { } //Length: 16
	}

	private ICollection System.Collections.IDictionary.Values
	{
		 get { } //Length: 16
	}

	public ValueCollection<TKey, TValue> Values
	{
		 get { } //Length: 100
	}

	public Dictionary`2() { }

	public Dictionary`2(int capacity) { }

	public Dictionary`2(IEqualityComparer<TKey> comparer) { }

	public Dictionary`2(int capacity, IEqualityComparer<TKey> comparer) { }

	public Dictionary`2(IDictionary<TKey, TValue> dictionary) { }

	public Dictionary`2(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer) { }

	protected Dictionary`2(SerializationInfo info, StreamingContext context) { }

	public void Add(TKey key, TValue value) { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	private void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	public int EnsureCapacity(int capacity) { }

	private int FindEntry(TKey key) { }

	public IEqualityComparer<TKey> get_Comparer() { }

	public int get_Count() { }

	public TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private int Initialize(int capacity) { }

	private static bool IsCompatibleKey(object key) { }

	public virtual void OnDeserialization(object sender) { }

	public bool Remove(TKey key, out TValue value) { }

	public bool Remove(TKey key) { }

	private void Resize(int newSize, bool forceNewHashCodes) { }

	private void Resize() { }

	public void set_Item(TKey key, TValue value) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private void System.Collections.IDictionary.Add(object key, object value) { }

	private bool System.Collections.IDictionary.Contains(object key) { }

	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	private bool System.Collections.IDictionary.get_IsReadOnly() { }

	private object System.Collections.IDictionary.get_Item(object key) { }

	private ICollection System.Collections.IDictionary.get_Keys() { }

	private ICollection System.Collections.IDictionary.get_Values() { }

	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	private void System.Collections.IDictionary.Remove(object key) { }

	private void System.Collections.IDictionary.set_Item(object key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryAdd(TKey key, TValue value) { }

	public bool TryGetValue(TKey key, out TValue value) { }

	private bool TryInsert(TKey key, TValue value, InsertionBehavior behavior) { }

}

