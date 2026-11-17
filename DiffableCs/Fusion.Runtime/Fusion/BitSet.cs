namespace Fusion;

[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct BitSet
{
	private readonly Span<ulong> _words; //Field offset: 0x0

	public int Length
	{
		 get { } //Length: 64
	}

	public BitSet(Span<ulong> words) { }

	public void Clear() { }

	public int get_Length() { }

	public bool IsSet(int bit) { }

	public void Set(int bit) { }

	public static int WordsRequired(int bitCount) { }

}

