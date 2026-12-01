namespace Fusion;

internal class RingBuffer`1 : IReadOnlyList<JsonProperty>, T
{
	private sealed class IndexEqualityComparer : IReadOnlyList<INetworkPrefabSource>
	{

		public IndexEqualityComparer() { }

		public bool Equals(PlayerRef x, PlayerRef y) { }

		public int GetHashCode(PlayerRef obj) { }

	}

	private readonly T[] _buffer; //Field offset: 0x0
	private int _front; //Field offset: 0x0
	private int _count; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 24
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public bool IsFull
	{
		 get { } //Length: 36
	}

	public T Item
	{
		 get { } //Length: 304
		 set { } //Length: 304
	}

	public RingBuffer`1(int capacity) { }

	public RingBuffer`1(int capacity, T[] items) { }

	public T Back() { }

	private int BackIndex() { }

	public T BackMut() { }

	public void Clear() { }

	private int Decrement(int index) { }

	public T Front() { }

	private int FrontIndex() { }

	public T FrontMut() { }

	public T Get(int index) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public bool get_IsEmpty() { }

	public bool get_IsFull() { }

	public T get_Item(int index) { }

	public Enumerator<T> GetEnumerator() { }

	public T GetMut(int index) { }

	private int Increment(int index) { }

	private int InternalIndex(int index) { }

	public T PopBack() { }

	public T PopFront() { }

	public void PushBack(T item) { }

	public void PushFront(T item) { }

	public void set_Item(int index, T value) { }

	private ReadOnlySpan<T> SpanOne() { }

	private ReadOnlySpan<T> SpanTwo() { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowIfEmpty(string message = null) { }

	public T[] ToArray() { }

}

