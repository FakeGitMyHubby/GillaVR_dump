namespace Fusion;

internal struct NetworkObjectPacketData : IStyleValue<BackgroundSize>
{
	public NetworkId Id; //Field offset: 0x0
	public Tick ResetTick; //Field offset: 0x4
	public NetworkObjectPacketFlags Flags; //Field offset: 0x8

	public override bool Equals(object obj) { }

	public bool Equals(NetworkObjectPacketData other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetworkObjectPacketData left, NetworkObjectPacketData right) { }

	public static bool op_Inequality(NetworkObjectPacketData left, NetworkObjectPacketData right) { }

	private bool PrintMembers(StringBuilder builder) { }

	public override string ToString() { }

}

