namespace Fusion;

public struct NetworkObjectChange
{
	public readonly NetworkId Id; //Field offset: 0x0
	public readonly PlayerRef Player; //Field offset: 0x4
	public readonly NetworkObjectChangeType ChangeType; //Field offset: 0x8
	public readonly ReadOnlySpan<ValueTuple<int, int>> WordsAffected; //Field offset: 0x10

	public NetworkObjectChange(NetworkId id, NetworkObjectChangeType changeType, PlayerRef player, ReadOnlySpan<ValueTuple<int, int>> wordsAffected) { }

	public override string ToString() { }

}

