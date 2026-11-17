namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(DictionaryDebugView`2))]
[DefaultMember("Item")]
public class ReadOnlyDictionary`2 : TKey, T, TKey, T, T, T, T, T
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__35 : T, T, T
	{
		private int <>1__state; //Field offset: 0x0
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		public ConcurrentDictionary<TKey, TValue> <>4__this; //Field offset: 0x0
		private Node<TKey, TValue>[] <buckets>5__2; //Field offset: 0x0
		private int <i>5__3; //Field offset: 0x0
		private Node<TKey, TValue> <current>5__4; //Field offset: 0x0

		private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 20
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 56
		}

		[DebuggerHidden]
		public <GetEnumerator>d__35(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private struct DictionaryEnumerator : T, T
	{
		private readonly IDictionary<TKey, TValue> _dictionary; //Field offset: 0x0
		private IEnumerator<KeyValuePair<TKey, TValue>> _enumerator; //Field offset: 0x0

		public object Current
		{
			 get { } //Length: 132
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 408
		}

		public object Key
		{
			 get { } //Length: 204
		}

		public object Value
		{
			 get { } //Length: 200
		}

		public DictionaryEnumerator(IDictionary<TKey, TValue> dictionary) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
	public sealed class KeyCollection : TScope, T, T, T, T
	{
		private readonly ICollection<TKey> _collection; //Field offset: 0x0
		private object _syncRoot; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 140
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
			 get { } //Length: 268
		}

		internal KeyCollection(ICollection<TKey> collection) { }

		internal KeyCollection() { }

		public void CopyTo(TKey[] array, int arrayIndex) { }

		public int get_Count() { }

		public IEnumerator<TKey> GetEnumerator() { }

		private void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }

		private void System.Collections.Generic.ICollection<TKey>.Clear() { }

		private bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }

		private bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private readonly IDictionary<TKey, TValue> m_dictionary; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0
	private KeyCollection<TKey, TValue> _keys; //Field offset: 0x0
	private ValueCollection<TKey, TValue> _values; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 140
	}

	public TValue Item
	{
		 get { } //Length: 156
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 244
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		 get { } //Length: 8
	}

	private TValue System.Collections.Generic.IDictionary<TKey,TValue>.Item
	{
		 get { } //Length: 156
		 set { } //Length: 72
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
		 get { } //Length: 268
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
		 get { } //Length: 176
		 set { } //Length: 72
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
		 get { } //Length: 244
	}

	public ReadOnlyDictionary`2(IDictionary<TKey, TValue> dictionary) { }

	public bool ContainsKey(TKey key) { }

	public int get_Count() { }

	public TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }

	private static bool IsCompatibleKey(object key) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Clear() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }

	private void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }

	private TValue System.Collections.Generic.IDictionary<TKey,TValue>.get_Item(TKey key) { }

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }

	private void System.Collections.Generic.IDictionary<TKey,TValue>.set_Item(TKey key, TValue value) { }

	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private void System.Collections.IDictionary.Add(object key, object value) { }

	private void System.Collections.IDictionary.Clear() { }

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

