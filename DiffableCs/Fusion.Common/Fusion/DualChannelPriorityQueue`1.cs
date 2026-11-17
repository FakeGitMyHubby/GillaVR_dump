namespace Fusion;

[DefaultMember("Item")]
internal class DualChannelPriorityQueue`1
{
	private const ulong UnorderedFlag = null; //Field offset: 0x0
	private const ulong PendingRemoval = null; //Field offset: 0x0
	private readonly List<ulong> _keys; //Field offset: 0x0
	private readonly List<T> _values; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 72
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sequence", "value"})]
	public ValueTuple<ulong, T> Item
	{
		 get { } //Length: 208
	}

	public DualChannelPriorityQueue`1() { }

	public void CleanUp(int start, int end) { }

	public void Clear() { }

	public int get_Count() { }

	public ValueTuple<ulong, T> get_Item(int i) { }

	public void InsertValue(int position, T value) { }

	public void MarkForCleanup(int position) { }

	public bool TryInsert(ulong key, T value) { }

	public bool TryInsertKey(ulong key, out int position) { }

}

