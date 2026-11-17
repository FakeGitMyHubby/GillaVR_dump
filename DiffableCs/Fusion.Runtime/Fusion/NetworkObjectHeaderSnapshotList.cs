namespace Fusion;

internal struct NetworkObjectHeaderSnapshotList
{
	public const int SIZE = null; //Field offset: 0x0
	public const int ALIGNMENT = null; //Field offset: 0x0
	private int _count; //Field offset: 0x0
	private NetworkObjectHeaderSnapshot _tail; //Field offset: 0x8
	private NetworkObjectHeaderSnapshot _head; //Field offset: 0x10

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public NetworkObjectHeaderSnapshot Latest
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public NetworkObjectHeaderSnapshot Oldest
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public void AddAfter(NetworkObjectHeaderSnapshot after, NetworkObjectHeaderSnapshot item) { }

	public void AddBefore(NetworkObjectHeaderSnapshot before, NetworkObjectHeaderSnapshot item) { }

	public void AddFirst(NetworkObjectHeaderSnapshot item) { }

	public void AddLast(NetworkObjectHeaderSnapshot item) { }

	[IsReadOnly]
	public int get_Count() { }

	[IsReadOnly]
	public NetworkObjectHeaderSnapshot get_Latest() { }

	[IsReadOnly]
	public NetworkObjectHeaderSnapshot get_Oldest() { }

	private bool IsInList(NetworkObjectHeaderSnapshot item) { }

	public void Remove(NetworkObjectHeaderSnapshot item) { }

	public NetworkObjectHeaderSnapshot RemoveLatest() { }

	public NetworkObjectHeaderSnapshot RemoveOldest() { }

}

