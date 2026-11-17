namespace Fusion;

internal struct WordList
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Offset", "Value"})]
	private ValueTuple<int, int>[] _words; //Field offset: 0x0
	private int _count; //Field offset: 0x8

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"offset", "value"})]
	public Span<ValueTuple<int, int>> AsSpan
	{
		[IsReadOnly]
		 get { } //Length: 120
	}

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public WordList(ReadOnlySpan<ValueTuple<int, int>> source) { }

	public void Add(int offset, int value) { }

	public void Clear() { }

	[IsReadOnly]
	public Span<ValueTuple<int, int>> get_AsSpan() { }

	[IsReadOnly]
	public int get_Count() { }

	public bool RemoveAll(OffsetSet offsetSet) { }

	public bool RemoveAll(int[] sortedOffsets) { }

}

