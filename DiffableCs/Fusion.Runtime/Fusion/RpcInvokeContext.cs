namespace Fusion;

[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct RpcInvokeContext
{
	public readonly NetworkRunner Runner; //Field offset: 0x0
	public readonly NetworkBehaviour TargetBehaviour; //Field offset: 0x8
	public readonly int Tick; //Field offset: 0x10
	public readonly PlayerRef Source; //Field offset: 0x14
	public readonly PlayerRef TargetPlayer; //Field offset: 0x18
	public readonly ReadOnlySpan<byte> Payload; //Field offset: 0x20
	public readonly Type TargetType; //Field offset: 0x30
	internal readonly bool* ValidationResult; //Field offset: 0x38

	public bool IsValidating
	{
		 get { } //Length: 16
	}

	public RpcDataReader PayloadReader
	{
		 get { } //Length: 24
	}

	public RpcInvokeContext(NetworkRunner runner, NetworkBehaviour target, int tick, PlayerRef source, PlayerRef targetPlayer, ReadOnlySpan<byte> payload, bool* validationResult, Type targetType = null) { }

	public bool get_IsValidating() { }

	public RpcDataReader get_PayloadReader() { }

}

