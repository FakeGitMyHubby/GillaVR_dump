namespace Fusion;

[DefaultMember("Item")]
public class SerializableDictionary`2 : SerializableDictionary, T, Action<ProBuilderMesh>, T, Action<PublishDraftItemResponse>, T
{
	public struct Enumerator : Action<ParameterDictionary>, T, Action<PlayFabError>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(0)]
		private RingBuffer<T> <ringBuffer>P; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		public T Current
		{
			[IsReadOnly]
			 get { } //Length: 76
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 112
		}

		public Enumerator(RingBuffer<T> ringBuffer) { }

		public void Dispose() { }

		[IsReadOnly]
		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public const string ItemsPropertyPath = null; //Field offset: 0x0
	public const string EntryKeyPropertyPath = null; //Field offset: 0x0
	[SerializeField]
	private Entry<TKey, TValue>[] _items; //Field offset: 0x0
	private List<ValueTuple<Entry<TKey, TValue>, int>> _duplicatesAndNulls; //Field offset: 0x0
	private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 112
	}

	private ICollection<KeyValuePair<TKey, TValue>> DictionaryAsCollection
	{
		 get { } //Length: 88
	}

	private Dictionary<TKey, TValue> Inner
	{
		 get { } //Length: 76
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public TValue Item
	{
		 get { } //Length: 128
		 set { } //Length: 136
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 112
	}

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 112
	}

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 112
	}

	public ValueCollection<TKey, TValue> Values
	{
		 get { } //Length: 112
	}

	public SerializableDictionary`2() { }

	public void Add(TKey key, TValue value) { }

	public virtual void Clear() { }

	public bool ContainsKey(TKey key) { }

	private Dictionary<TKey, TValue> CreateDictionary() { }

	public int get_Count() { }

	private ICollection<KeyValuePair<TKey, TValue>> get_DictionaryAsCollection() { }

	private Dictionary<TKey, TValue> get_Inner() { }

	public bool get_IsReadOnly() { }

	public TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	public bool Remove(TKey key) { }

	public void Reset() { }

	public void set_Item(TKey key, TValue value) { }

	public void Store() { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(TKey key, out TValue value) { }

	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	public static SerializableDictionary<TKey, TValue> Wrap(Dictionary<TKey, TValue> dictionary) { }

}

