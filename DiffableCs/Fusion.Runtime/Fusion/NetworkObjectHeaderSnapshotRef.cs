namespace Fusion;

[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct NetworkObjectHeaderSnapshotRef
{
	private readonly NetworkObjectHeaderSnapshot _snapshot; //Field offset: 0x0

	public NetworkObjectHeader Header
	{
		 get { } //Length: 100
	}

	internal Span<int> Raw
	{
		 get { } //Length: 136
	}

	public ulong SnapshotCRC
	{
		 get { } //Length: 20
	}

	public Tick Tick
	{
		 get { } //Length: 24
	}

	public bool Valid
	{
		 get { } //Length: 16
	}

	public NetworkObjectHeaderSnapshotRef(NetworkObjectHeaderSnapshot snapshot) { }

	public void CopyFrom(NetworkObjectMeta source) { }

	internal void CopyFrom(NetworkObjectMeta source, OffsetSet ignoredOffsets) { }

	public void CopyFrom(NetworkObjectHeaderSnapshotRef source) { }

	public void CopyTo(NetworkObjectMeta destination) { }

	public void CopyTo(int[] destination) { }

	public void CopyTo(NetworkObjectHeaderSnapshotRef destination) { }

	public NetworkObjectHeader get_Header() { }

	internal Span<int> get_Raw() { }

	public ulong get_SnapshotCRC() { }

	public Tick get_Tick() { }

	public bool get_Valid() { }

	internal int* GetBehaviourPtr(NetworkBehaviour behaviour) { }

	public static NetworkObjectHeaderSnapshotRef op_Implicit(NetworkObjectHeaderSnapshot snapshot) { }

}

