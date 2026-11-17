namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
public class SortedDictionary`2 : T, T3, T, T3, T, T3, T, T3
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public bool found; //Field offset: 0x0
		public TValue value; //Field offset: 0x0

		public <>c__DisplayClass34_0() { }

		internal bool <ContainsValue>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public int index; //Field offset: 0x0
		public object[] objects; //Field offset: 0x0

		public <>c__DisplayClass6_0() { }

		internal bool <System.Collections.ICollection.CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

	}

	public struct Enumerator : T, T1, T, T1
	{
		private Enumerator<KeyValuePair<TKey, TValue>> _treeEnum; //Field offset: 0x0
		private int _getEnumeratorRetType; //Field offset: 0x0

		public KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 108
		}

		internal bool NotStartedOrEnded
		{
			 get { } //Length: 108
		}

		private DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			 get { } //Length: 356
		}

		private object System.Collections.IDictionaryEnumerator.Key
		{
			 get { } //Length: 248
		}

		private object System.Collections.IDictionaryEnumerator.Value
		{
			 get { } //Length: 200
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 620
		}

		internal Enumerator(SortedDictionary<TKey, TValue> dictionary, int getEnumeratorRetType) { }

		public void Dispose() { }

		public KeyValuePair<TKey, TValue> get_Current() { }

		internal bool get_NotStartedOrEnded() { }

		public bool MoveNext() { }

		internal void Reset() { }

		private DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }

		private object System.Collections.IDictionaryEnumerator.get_Key() { }

		private object System.Collections.IDictionaryEnumerator.get_Value() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView`2))]
	public sealed class KeyCollection : T1, T, T4, T, T4
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public TKey[] array; //Field offset: 0x0
			public int index; //Field offset: 0x0

			public <>c__DisplayClass5_0() { }

			internal bool <CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		public struct Enumerator : T, T1, T
		{
			private Enumerator<TKey, TValue> _dictEnum; //Field offset: 0x0

			public TKey Current
			{
				 get { } //Length: 104
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 220
			}

			internal Enumerator(SortedDictionary<TKey, TValue> dictionary) { }

			public void Dispose() { }

			public TKey get_Current() { }

			public bool MoveNext() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

		}

		public struct Enumerator : T, T3, T, T3, T
		{
			private LinkedList<T> _list; //Field offset: 0x0
			private LinkedListNode<T> _node; //Field offset: 0x0
			private int _version; //Field offset: 0x0
			private T _current; //Field offset: 0x0
			private int _index; //Field offset: 0x0

			public T Current
			{
				 get { } //Length: 12
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 200
			}

			internal Enumerator(LinkedList<T> list) { }

			private Enumerator(SerializationInfo info, StreamingContext context) { }

			public void Dispose() { }

			public T get_Current() { }

			public bool MoveNext() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

			private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

			private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

		}

		private SortedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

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

		public KeyCollection(SortedDictionary<TKey, TValue> dictionary) { }

		public void CopyTo(TKey[] array, int index) { }

		public int get_Count() { }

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

	internal sealed class KeyValuePairComparer
	{
		internal IComparer<TKey> keyComparer; //Field offset: 0x0

		public KeyValuePairComparer(IComparer<TKey> keyComparer) { }

		public override int Compare(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y) { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView`2))]
	public sealed class ValueCollection : T3, T, T3, T, T3
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public TValue[] array; //Field offset: 0x0
			public int index; //Field offset: 0x0

			public <>c__DisplayClass5_0() { }

			internal bool <CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public int index; //Field offset: 0x0
			public object[] objects; //Field offset: 0x0

			public <>c__DisplayClass6_0() { }

			internal bool <System.Collections.ICollection.CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		public struct Enumerator : T, T3, T
		{
			private Enumerator<TKey, TValue> _dictEnum; //Field offset: 0x0

			public TValue Current
			{
				 get { } //Length: 100
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 168
			}

			internal Enumerator(SortedDictionary<TKey, TValue> dictionary) { }

			public void Dispose() { }

			public TValue get_Current() { }

			public bool MoveNext() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

		}

		private SortedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 32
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
			 get { } //Length: 164
		}

		public ValueCollection(SortedDictionary<TKey, TValue> dictionary) { }

		public void CopyTo(TValue[] array, int index) { }

		public int get_Count() { }

		private void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

		private void System.Collections.Generic.ICollection<TValue>.Clear() { }

		private bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

		private bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

		private IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private KeyCollection<TKey, TValue> _keys; //Field offset: 0x0
	private ValueCollection<TKey, TValue> _values; //Field offset: 0x0
	private TreeSet<KeyValuePair<TKey, TValue>> _set; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 32
	}

	public TValue Item
	{
		 get { } //Length: 196
		 set { } //Length: 268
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
		 get { } //Length: 164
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
		 get { } //Length: 188
		 set { } //Length: 812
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

	public SortedDictionary`2() { }

	public SortedDictionary`2(IComparer<TKey> comparer) { }

	public void Add(TKey key, TValue value) { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	public int get_Count() { }

	public TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	private static bool IsCompatibleKey(object key) { }

	public bool Remove(TKey key) { }

	public void set_Item(TKey key, TValue value) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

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

