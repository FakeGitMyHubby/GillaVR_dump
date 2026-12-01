namespace Fusion;

public struct NetworkLinkedList`1 : IReadOnlyDictionary<K, V>, T, IReadOnlyDictionary<K, V>
{
	private sealed class <>c__DisplayClass0_0
	{
		public NetworkLinkedList<V> list; //Field offset: 0x0

		public <>c__DisplayClass0_0() { }

		internal V[] <.ctor>b__0() { }

	}

	public struct Enumerator : T, IReadOnlyDictionary<TKey, TValue>, T
	{
		private bool _first; //Field offset: 0x0
		private int _head; //Field offset: 0x0
		private NetworkLinkedList<K> _list; //Field offset: 0x0

		public K Current
		{
			 get { } //Length: 372
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 296
		}

		internal Enumerator(NetworkLinkedList<K> list) { }

		public void Dispose() { }

		public K get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public const int ELEMENT_WORDS = null; //Field offset: 0x0
	public const int META_WORDS = null; //Field offset: 0x0
	private const int COUNT = null; //Field offset: 0x0
	private const int HEAD = null; //Field offset: 0x0
	private const int TAIL = null; //Field offset: 0x0
	private const int PREV = null; //Field offset: 0x0
	private const int NEXT = null; //Field offset: 0x0
	private const int INVALID = null; //Field offset: 0x0
	private const int OFFSET = null; //Field offset: 0x0
	private int* _data; //Field offset: 0x0
	private int _stride; //Field offset: 0x0
	private int _capacity; //Field offset: 0x0
	private IElementReaderWriter<T> _rw; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 12
		private set { } //Length: 12
	}

	private int Head
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public T Item
	{
		 get { } //Length: 396
		 set { } //Length: 516
	}

	private int Tail
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public NetworkLinkedList`1(byte* data, int capacity, IElementReaderWriter<T> rw) { }

	public void Add(T value) { }

	public void Clear() { }

	public bool Contains(T value) { }

	public bool Contains(T value, IEqualityComparer<T> comparer) { }

	private int EntryInt(int entryIndex, int field) { }

	private int EntryOffset(int index) { }

	private int FindFreeEntry() { }

	private void Fusion.INetworkLinkedList.Add(object item) { }

	public T Get(int index) { }

	public int get_Capacity() { }

	public int get_Count() { }

	private int get_Head() { }

	public T get_Item(int index) { }

	private int get_Tail() { }

	private int GetEntryIndexByListIndex(int listIndex) { }

	public Enumerator<T> GetEnumerator() { }

	public int IndexOf(T value) { }

	public int IndexOf(T value, IEqualityComparer<T> equalityComparer) { }

	private T ReadElement(int entryIndex) { }

	public NetworkLinkedList<T> Remap(void* list) { }

	public bool Remove(T value) { }

	public bool Remove(T value, IEqualityComparer<T> equalityComparer) { }

	private void RemoveEntry(int entryIndex) { }

	public T Set(int index, T value) { }

	private void set_Count(int value) { }

	private void set_Head(int value) { }

	public void set_Item(int index, T value) { }

	private void set_Tail(int value) { }

	private void SetEntryInt(int entryIndex, int field, int value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

	private void WriteElement(int entryIndex, T value) { }

}

