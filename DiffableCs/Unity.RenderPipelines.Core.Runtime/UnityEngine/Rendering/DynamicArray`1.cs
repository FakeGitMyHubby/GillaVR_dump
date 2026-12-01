namespace UnityEngine.Rendering;

public class DynamicArray`1
{
	public struct Iterator
	{
		private readonly DynamicArray<TKey> owner; //Field offset: 0x0
		private int index; //Field offset: 0x0

		public TKey Current
		{
			 get { } //Length: 76
		}

		public Iterator(DynamicArray<TKey> setOwner) { }

		public TKey get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	public struct RangeEnumerable
	{
		internal struct UlongKeyGetter : T
		{

			public ulong Get(ref ulong v) { }

		}

		public RangeIterator<T> iterator; //Field offset: 0x0

		public RangeIterator<T> GetEnumerator() { }

	}

	public struct RangeIterator
	{
		private readonly DynamicArray<T> owner; //Field offset: 0x0
		private int index; //Field offset: 0x0
		private int first; //Field offset: 0x0
		private int last; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 76
		}

		public RangeIterator(DynamicArray<T> setOwner, int first, int numItems) { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	protected T[] m_Array; //Field offset: 0x0
	private int <size>k__BackingField; //Field offset: 0x0

	public int capacity
	{
		 get { } //Length: 24
	}

	public T Item
	{
		 get { } //Length: 48
	}

	public int size
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public DynamicArray`1() { }

	public DynamicArray`1(int size) { }

	public DynamicArray`1(int capacity, bool resize) { }

	public DynamicArray`1(DynamicArray<T> deepCopy) { }

	public int Add(in T value) { }

	public void AddRange(DynamicArray<T> array) { }

	protected internal void BumpVersion() { }

	public void Clear() { }

	public bool Contains(T item) { }

	public int FindIndex(Predicate<T> match) { }

	public int FindIndex(int startIndex, int count, Predicate<T> match) { }

	public int get_capacity() { }

	public T get_Item(int index) { }

	public int get_size() { }

	public Iterator<T> GetEnumerator() { }

	public int IndexOf(T item, int index, int count) { }

	public int IndexOf(T item, int index) { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	public static T[] op_Implicit(DynamicArray<T> array) { }

	public static ReadOnlySpan<T> op_Implicit(DynamicArray<T> array) { }

	public static Span<T> op_Implicit(DynamicArray<T> array) { }

	public bool Remove(T item) { }

	public void RemoveAt(int index) { }

	public void RemoveRange(int index, int count) { }

	public void Reserve(int newCapacity, bool keepContent = null) { }

	public void Resize(int newSize, bool keepContent = null) { }

	public void ResizeAndClear(int newSize) { }

	protected void set_size(int value) { }

	public RangeEnumerable<T> SubRange(int first, int numItems) { }

}

