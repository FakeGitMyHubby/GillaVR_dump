namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
public class SortedList`2 : T, T3, T, T3, T, T3, T, T3
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_1
	{
		public EqualityComparer<TValue> valueComparer; //Field offset: 0x0
		public <>c__DisplayClass34_0<TKey, TValue> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass34_1() { }

		internal bool <ContainsValue>b__1(Node<KeyValuePair<TKey, TValue>> node) { }

	}

	private struct Enumerator : T, T3, T, T3
	{
		private SortedList<TKey, TValue> _sortedList; //Field offset: 0x0
		private TKey _key; //Field offset: 0x0
		private TValue _value; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private int _getEnumeratorRetType; //Field offset: 0x0

		public KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 92
		}

		private DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			 get { } //Length: 276
		}

		private object System.Collections.IDictionaryEnumerator.Key
		{
			 get { } //Length: 196
		}

		private object System.Collections.IDictionaryEnumerator.Value
		{
			 get { } //Length: 200
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 448
		}

		internal Enumerator(SortedList<TKey, TValue> sortedList, int getEnumeratorRetType) { }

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
	[DefaultMember("Item")]
	private sealed class KeyList : T, T3, T, T3, T
	{
		private SortedList<TKey, TValue> _dict; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 24
		}

		public bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public TKey Item
		{
			 get { } //Length: 32
			 set { } //Length: 72
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 164
		}

		internal KeyList(SortedList<TKey, TValue> dictionary) { }

		public void Add(TKey key) { }

		public void Clear() { }

		public bool Contains(TKey key) { }

		public void CopyTo(TKey[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public TKey get_Item(int index) { }

		public IEnumerator<TKey> GetEnumerator() { }

		public int IndexOf(TKey key) { }

		public void Insert(int index, TKey value) { }

		public bool Remove(TKey key) { }

		public void RemoveAt(int index) { }

		public void set_Item(int index, TKey value) { }

		private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private sealed class SortedListKeyEnumerator : T, T3, T
	{
		private SortedList<TKey, TValue> _sortedList; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private TKey _currentKey; //Field offset: 0x0

		public TKey Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 148
		}

		internal SortedListKeyEnumerator(SortedList<TKey, TValue> sortedList) { }

		public void Dispose() { }

		public TKey get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private sealed class SortedListValueEnumerator : T3, T, T3
	{
		private SortedList<TKey, TValue> _sortedList; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private TValue _currentValue; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 156
		}

		internal SortedListValueEnumerator(SortedList<TKey, TValue> sortedList) { }

		public void Dispose() { }

		public TValue get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private TKey[] keys; //Field offset: 0x0
	private TValue[] values; //Field offset: 0x0
	private int _size; //Field offset: 0x0
	private int version; //Field offset: 0x0
	private IComparer<TKey> comparer; //Field offset: 0x0
	private KeyList<TKey, TValue> keyList; //Field offset: 0x0
	private ValueList<TKey, TValue> valueList; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0

	public int Capacity
	{
		 set { } //Length: 504
	}

	public IComparer<TKey> Comparer
	{
		 get { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public TValue Item
	{
		 get { } //Length: 224
		 set { } //Length: 196
	}

	public IList<TKey> Keys
	{
		 get { } //Length: 16
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		 get { } //Length: 8
	}

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 16
	}

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 16
	}

	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 16
	}

	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 16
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

	private bool System.Collections.IDictionary.IsReadOnly
	{
		 get { } //Length: 8
	}

	private object System.Collections.IDictionary.Item
	{
		 get { } //Length: 260
		 set { } //Length: 576
	}

	private ICollection System.Collections.IDictionary.Keys
	{
		 get { } //Length: 16
	}

	private ICollection System.Collections.IDictionary.Values
	{
		 get { } //Length: 16
	}

	public IList<TValue> Values
	{
		 get { } //Length: 16
	}

	public SortedList`2() { }

	public SortedList`2(int capacity) { }

	public SortedList`2(IComparer<TKey> comparer) { }

	public void Add(TKey key, TValue value) { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	private void EnsureCapacity(int min) { }

	public IComparer<TKey> get_Comparer() { }

	public int get_Count() { }

	public TValue get_Item(TKey key) { }

	public IList<TKey> get_Keys() { }

	public IList<TValue> get_Values() { }

	private TValue GetByIndex(int index) { }

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }

	private TKey GetKey(int index) { }

	private KeyList<TKey, TValue> GetKeyListHelper() { }

	private ValueList<TKey, TValue> GetValueListHelper() { }

	public int IndexOfKey(TKey key) { }

	public int IndexOfValue(TValue value) { }

	private void Insert(int index, TKey key, TValue value) { }

	private static bool IsCompatibleKey(object key) { }

	public bool Remove(TKey key) { }

	public void RemoveAt(int index) { }

	public void set_Capacity(int value) { }

	public void set_Item(TKey key, TValue value) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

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

	public bool TryGetValue(TKey key, out TValue value) { }

}

