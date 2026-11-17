namespace Fusion;

public struct NetworkObjectHeaderPtr
{
	public NetworkObjectHeader* Ptr; //Field offset: 0x0

	public Span<int> Data
	{
		[IsReadOnly]
		 get { } //Length: 96
	}

	public NetworkObjectHeaderFlags Flags
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public NetworkId Id
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public NetworkId NestingRoot
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public NetworkObjectTypeId Type
	{
		[IsReadOnly]
		 get { } //Length: 24
	}

	public NetworkObjectHeaderPtr(NetworkObjectHeader* ptr) { }

	[IsReadOnly]
	public Span<int> get_Data() { }

	[IsReadOnly]
	public NetworkObjectHeaderFlags get_Flags() { }

	[IsReadOnly]
	public NetworkId get_Id() { }

	[IsReadOnly]
	public NetworkId get_NestingRoot() { }

	[IsReadOnly]
	public NetworkObjectTypeId get_Type() { }

}

