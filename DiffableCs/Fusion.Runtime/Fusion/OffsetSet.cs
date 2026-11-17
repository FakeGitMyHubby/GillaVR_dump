namespace Fusion;

internal class OffsetSet
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int[] <sortedOffsets>P; //Field offset: 0x10

	public int[] AsArray
	{
		 get { } //Length: 8
	}

	public bool IsEmpty
	{
		 get { } //Length: 32
	}

	public ReadOnlySpan<int> Values
	{
		 get { } //Length: 72
	}

	public OffsetSet(int[] sortedOffsets) { }

	public int[] get_AsArray() { }

	public bool get_IsEmpty() { }

	public ReadOnlySpan<int> get_Values() { }

	public bool TryFind(int offset, ref int index) { }

}

