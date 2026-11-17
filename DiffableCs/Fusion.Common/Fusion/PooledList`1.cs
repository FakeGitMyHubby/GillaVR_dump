namespace Fusion;

internal struct PooledList`1 : IEnumerator<U>
{
	private ArrayPool<T> _pool; //Field offset: 0x0
	private T[] _array; //Field offset: 0x0
	private T _single; //Field offset: 0x0
	private int _count; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 32
	}

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public PooledList`1(ArrayPool<T> pool, int capacity = null) { }

	public void Add(T item) { }

	public IEnumerable<T> AsEnumerable() { }

	public Span<T> AsSpan() { }

	[Obsolete("Do not call directly. Use Simulation methods, as they do trace references.")]
	public void Dispose() { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public int get_Count() { }

	[IsReadOnly]
	public bool get_IsValid() { }

	private void Grow() { }

	public static Span<T> op_Implicit(PooledList<T> list) { }

	public static ReadOnlySpan<T> op_Implicit(PooledList<T> list) { }

	public void Resize(int count) { }

}

