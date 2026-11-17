namespace Photon.Client;

public class ByteArraySlicePool
{
	private int minStackIndex; //Field offset: 0x10
	internal readonly Stack<ByteArraySlice>[] poolTiers; //Field offset: 0x18
	private int allocationCounter; //Field offset: 0x20

	public int AllocationCounter
	{
		 get { } //Length: 8
	}

	public int MinStackIndex
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public ByteArraySlicePool() { }

	public ByteArraySlice Acquire(byte[] buffer, int offset = null, int count = null) { }

	public ByteArraySlice Acquire(int minByteCount) { }

	public void ClearPools(int lower = null, int upper = null) { }

	public int get_AllocationCounter() { }

	public int get_MinStackIndex() { }

	private ByteArraySlice PopOrCreate(Stack<ByteArraySlice> stack, int stackIndex) { }

	internal bool Release(ByteArraySlice slice, int stackIndex) { }

	public void set_MinStackIndex(int value) { }

}

