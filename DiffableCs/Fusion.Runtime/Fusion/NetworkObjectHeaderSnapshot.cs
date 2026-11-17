namespace Fusion;

internal class NetworkObjectHeaderSnapshot
{
	internal NetworkObjectHeaderSnapshot Prev; //Field offset: 0x10
	internal NetworkObjectHeaderSnapshot Next; //Field offset: 0x18
	public Tick Tick; //Field offset: 0x20
	public int WordCount; //Field offset: 0x24
	private int* _ptr; //Field offset: 0x28

	public NetworkObjectHeader Header
	{
		 get { } //Length: 92
	}

	public NetworkObjectHeaderPtr HeaderPtr
	{
		 get { } //Length: 92
	}

	public Span<int> Raw
	{
		 get { } //Length: 128
	}

	public NetworkObjectHeaderSnapshot() { }

	public void AllocRaw(Allocator allocator, int wordCount) { }

	internal ulong BuildCRC() { }

	public NetworkObjectHeaderSnapshot Clone(Simulation simulation) { }

	public void CopyFrom(NetworkObjectMeta source) { }

	public void CopyFrom(NetworkObjectHeaderSnapshot source) { }

	public void CopyTo(int[] destination) { }

	public void CopyTo(NetworkObjectMeta destination) { }

	public void CopyTo(NetworkObjectHeaderSnapshot destination) { }

	public void FreeRaw(Allocator allocator) { }

	public NetworkObjectHeader get_Header() { }

	public NetworkObjectHeaderPtr get_HeaderPtr() { }

	public Span<int> get_Raw() { }

	internal int* GetBehaviourPtr(NetworkBehaviour behaviour) { }

	public void PoolInit(Simulation simulation, int wordCount) { }

	public void PoolReset(Simulation simulation) { }

}

