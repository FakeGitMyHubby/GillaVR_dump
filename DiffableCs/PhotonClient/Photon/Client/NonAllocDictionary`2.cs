namespace Photon.Client;

[DebuggerDisplay("{_nodes.Length} nodes, used {Count}")]
[DefaultMember("Item")]
public class NonAllocDictionary`2 : IEnumerable<KeyValuePair<int, int>>, T, IEnumerable<KeyValuePair<object, object>>, T
{
	public struct KeyIterator : T, IEnumerable<KeyValuePair<TEnumeratorKey, TEnumeratorValue>>, T
	{
		private int _index; //Field offset: 0x0
		private NonAllocDictionary<K, V> _dict; //Field offset: 0x0

		public K Current
		{
			 get { } //Length: 76
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		public KeyIterator(NonAllocDictionary<K, V> dictionary) { }

		public void Dispose() { }

		public K get_Current() { }

		public KeyIterator<K, V> GetEnumerator() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct PairIterator : T, IEnumerable<KeyValuePair<byte, object>>, T
	{
		private int _index; //Field offset: 0x0
		private NonAllocDictionary<K, V> _dict; //Field offset: 0x0

		public KeyValuePair<K, V> Current
		{
			 get { } //Length: 152
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 160
		}

		public PairIterator(NonAllocDictionary<K, V> dictionary) { }

		public void Dispose() { }

		public KeyValuePair<K, V> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct ValueIterator : IEnumerable<KeyValuePair<TEnumeratorKey, TEnumeratorValue>>, T, IEnumerable<KeyValuePair<K, V>>
	{
		private int _index; //Field offset: 0x0
		private NonAllocDictionary<K, V> _dict; //Field offset: 0x0

		public V Current
		{
			 get { } //Length: 76
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 124
		}

		public ValueIterator(NonAllocDictionary<K, V> dictionary) { }

		public void Dispose() { }

		public V get_Current() { }

		public ValueIterator<K, V> GetEnumerator() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private static uint[] _primeTableUInt; //Field offset: 0x0
	[DebuggerBrowsable(0)]
	private int _freeHead; //Field offset: 0x0
	[DebuggerBrowsable(0)]
	private int _freeCount; //Field offset: 0x0
	[DebuggerBrowsable(0)]
	private int _usedCount; //Field offset: 0x0
	[DebuggerBrowsable(0)]
	private uint _capacity; //Field offset: 0x0
	[DebuggerBrowsable(0)]
	private int[] _buckets; //Field offset: 0x0
	private Node<K, V>[] _nodes; //Field offset: 0x0
	[DebuggerBrowsable(0)]
	private bool isReadOnly; //Field offset: 0x0
	[DebuggerBrowsable(0)]
	private ICollection<K> keys; //Field offset: 0x0
	[DebuggerBrowsable(0)]
	private ICollection<V> values; //Field offset: 0x0

	public uint Capacity
	{
		 get { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 16
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public V Item
	{
		 get { } //Length: 192
		 set { } //Length: 252
	}

	[DebuggerBrowsable(0)]
	public KeyIterator<K, V> Keys
	{
		 get { } //Length: 52
	}

	[DebuggerBrowsable(0)]
	private ICollection<K> System.Collections.Generic.IDictionary<K,V>.Keys
	{
		 get { } //Length: 8
	}

	[DebuggerBrowsable(0)]
	private ICollection<V> System.Collections.Generic.IDictionary<K,V>.Values
	{
		 get { } //Length: 8
	}

	[DebuggerBrowsable(0)]
	public ValueIterator<K, V> Values
	{
		 get { } //Length: 52
	}

	private static NonAllocDictionary`2() { }

	public NonAllocDictionary`2(uint capacity = null) { }

	public void Add(KeyValuePair<K, V> item) { }

	public void Add(K key, V val) { }

	private static void Assert(bool condition) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<K, V> item) { }

	public bool ContainsKey(K key) { }

	private void Expand() { }

	private int FindNode(K key) { }

	public uint get_Capacity() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public V get_Item(K key) { }

	public KeyIterator<K, V> get_Keys() { }

	public ValueIterator<K, V> get_Values() { }

	public PairIterator<K, V> GetEnumerator() { }

	private static uint GetNextPrime(uint value) { }

	private void Insert(K key, V val) { }

	private static bool IsPrimeFromList(uint value) { }

	public bool Remove(KeyValuePair<K, V> item) { }

	public bool Remove(K key) { }

	public void Set(K key, V val) { }

	public void set_Item(K key, V value) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<K,V>>.CopyTo(KeyValuePair<K, V>[] array, int index) { }

	private ICollection<K> System.Collections.Generic.IDictionary<K,V>.get_Keys() { }

	private ICollection<V> System.Collections.Generic.IDictionary<K,V>.get_Values() { }

	private IEnumerator<KeyValuePair<K, V>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<K,V>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(K key, out V val) { }

}

