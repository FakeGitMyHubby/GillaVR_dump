namespace Fusion;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(DebuggerProxy))]
[DefaultMember("Item")]
public struct NetworkDictionary`2 : Action<ProBuilderMesh>, T, Action<object>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public NetworkDictionary<K, V> dict; //Field offset: 0x0

		public <>c__DisplayClass0_0() { }

		internal KeyValuePair<K, V>[] <.ctor>b__0() { }

	}

	public struct Enumerator : T, Action<PressKey>, T
	{
		private int _bucket; //Field offset: 0x0
		private int _entry; //Field offset: 0x0
		private NetworkDictionary<K, V> _dict; //Field offset: 0x0

		public KeyValuePair<K, V> Current
		{
			[IsReadOnly]
			 get { } //Length: 296
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		internal Enumerator(NetworkDictionary<K, V> dict) { }

		public void Dispose() { }

		[IsReadOnly]
		public KeyValuePair<K, V> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public const int META_WORD_COUNT = null; //Field offset: 0x0
	private const int FREE_OFFSET = null; //Field offset: 0x0
	private const int FREE_COUNT_OFFSET = null; //Field offset: 0x0
	private const int USED_COUNT_OFFSET = null; //Field offset: 0x0
	private const int INVALID_ENTRY = null; //Field offset: 0x0
	private int* _data; //Field offset: 0x0
	private int _capacity; //Field offset: 0x0
	private int _nxtOffset; //Field offset: 0x0
	private int _keyOffset; //Field offset: 0x0
	private int _valOffset; //Field offset: 0x0
	private int _entryStride; //Field offset: 0x0
	private int _bucketsOffset; //Field offset: 0x0
	private int _entriesOffset; //Field offset: 0x0
	private IElementReaderWriter<K> _keyReaderWriter; //Field offset: 0x0
	private IElementReaderWriter<V> _valReaderWriter; //Field offset: 0x0
	private EqualityComparer<K> _equalityComparer; //Field offset: 0x0

	private int _free
	{
		[IsReadOnly]
		 get { } //Length: 12
		 set { } //Length: 12
	}

	private int _freeCount
	{
		[IsReadOnly]
		 get { } //Length: 12
		 set { } //Length: 12
	}

	private int _usedCount
	{
		[IsReadOnly]
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 156
	}

	public V Item
	{
		 get { } //Length: 72
		 set { } //Length: 80
	}

	public NetworkDictionary`2(int* data, int capacity, IElementReaderWriter<K> keyReaderWriter, IElementReaderWriter<V> valReaderWriter) { }

	public bool Add(K key, V value) { }

	public void Clear() { }

	private void ClrEntry(int entry) { }

	public bool ContainsKey(K key) { }

	public bool ContainsValue(V value, IEqualityComparer<V> equalityComparer = null) { }

	private int EntryOffset(int entry) { }

	private int Find(K key) { }

	private void Fusion.INetworkDictionary.Add(object item) { }

	public V Get(K key) { }

	[IsReadOnly]
	private int get__free() { }

	[IsReadOnly]
	private int get__freeCount() { }

	[IsReadOnly]
	private int get__usedCount() { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public int get_Count() { }

	public V get_Item(K key) { }

	private int GetBucket(uint bucket) { }

	private uint GetBucketFromHashCode(int hash) { }

	public Enumerator<K, V> GetEnumerator() { }

	private K GetKey(int entry) { }

	private int GetKeyHashCode(K key) { }

	private int GetNxt(int entry) { }

	private V GetVal(int entry) { }

	private void Init(int capacity, IElementReaderWriter<K> keyReaderWriter, IElementReaderWriter<V> valReaderWriter) { }

	private int Insert(K key, V val) { }

	public static NetworkDictionaryReadOnly<K, V> op_Implicit(NetworkDictionary<K, V> value) { }

	public bool Remove(K key, out V value) { }

	public bool Remove(K key) { }

	public V Set(K key, V value) { }

	private void set__free(int value) { }

	private void set__freeCount(int value) { }

	private void set__usedCount(int value) { }

	public void set_Item(K key, V value) { }

	private void SetBucket(uint bucket, int value) { }

	private void SetKey(int entry, K key) { }

	private void SetNxt(int entry, int next) { }

	private void SetVal(int entry, V val) { }

	private IEnumerator<KeyValuePair<K, V>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<K,V>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public KeyValuePair<K, V>[] ToArray() { }

	public NetworkDictionaryReadOnly<K, V> ToReadOnly() { }

	public bool TryGet(K key, out V value) { }

}

