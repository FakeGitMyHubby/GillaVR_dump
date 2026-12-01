namespace Fusion;

internal struct WordList
{
	private ValueTuple<int, int>[] _words; //Field offset: 0x0
	private int _count; //Field offset: 0x8

	public Span<ValueTuple<int, int>> AsSpan
	{
		 get { } //Length: 120
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public WordList(ReadOnlySpan<ValueTuple<int, int>> source) { }

	public void Add(int offset, int value) { }

	public void Clear() { }

	public Span<ValueTuple<int, int>> get_AsSpan() { }

	public int get_Count() { }

	public bool RemoveAll(OffsetSet offsetSet) { }

	public bool RemoveAll(int[] sortedOffsets) { }

}

