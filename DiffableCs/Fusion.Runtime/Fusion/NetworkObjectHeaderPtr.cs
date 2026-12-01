namespace Fusion;

public struct NetworkObjectHeaderPtr
{
	public NetworkObjectHeader* Ptr; //Field offset: 0x0

	public Span<int> Data
	{
		 get { } //Length: 96
	}

	public NetworkObjectHeaderFlags Flags
	{
		 get { } //Length: 24
	}

	public NetworkId Id
	{
		 get { } //Length: 24
	}

	public NetworkId NestingRoot
	{
		 get { } //Length: 24
	}

	public NetworkObjectTypeId Type
	{
		 get { } //Length: 24
	}

	public NetworkObjectHeaderPtr(NetworkObjectHeader* ptr) { }

	public Span<int> get_Data() { }

	public NetworkObjectHeaderFlags get_Flags() { }

	public NetworkId get_Id() { }

	public NetworkId get_NestingRoot() { }

	public NetworkObjectTypeId get_Type() { }

}

