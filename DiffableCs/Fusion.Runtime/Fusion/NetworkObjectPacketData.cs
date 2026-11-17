namespace Fusion;

internal struct NetworkObjectPacketData : T
{
	public NetworkId Id; //Field offset: 0x0
	public Tick ResetTick; //Field offset: 0x4
	public NetworkObjectPacketFlags Flags; //Field offset: 0x8

	[CompilerGenerated]
	[IsReadOnly]
	public override bool Equals(object obj) { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool Equals(NetworkObjectPacketData other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public override int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(NetworkObjectPacketData left, NetworkObjectPacketData right) { }

	[CompilerGenerated]
	public static bool op_Inequality(NetworkObjectPacketData left, NetworkObjectPacketData right) { }

	[CompilerGenerated]
	[IsReadOnly]
	private bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	[IsReadOnly]
	public override string ToString() { }

}

