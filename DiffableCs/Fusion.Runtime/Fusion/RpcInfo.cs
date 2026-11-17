namespace Fusion;

[IsReadOnly]
public struct RpcInfo
{
	public readonly Tick Tick; //Field offset: 0x0
	public readonly PlayerRef Source; //Field offset: 0x4
	public readonly RpcChannel Channel; //Field offset: 0x8
	private readonly nint _validationResult; //Field offset: 0x10
	public readonly bool IsInvokeLocal; //Field offset: 0x18

	public bool IsValidating
	{
		 get { } //Length: 16
	}

	private RpcInfo(Tick tick, PlayerRef source, bool isInvokeLocal, RpcChannel channel, bool* validationResult) { }

	public void Cancel() { }

	public static RpcInfo FromLocal(NetworkRunner runner, RpcChannel channel, RpcHostMode hostMode) { }

	public static RpcInfo FromRemote(in RpcInvokeContext context, RpcHostMode hostMode, RpcChannel channel) { }

	public bool get_IsValidating() { }

	internal static PlayerRef ResolveLocalSourcePlayer(NetworkRunner runner, PlayerRef source, RpcHostMode hostMode) { }

	internal static PlayerRef ResolveRemoteSourcePlayer(NetworkRunner runner, PlayerRef source, RpcHostMode hostMode) { }

	public override string ToString() { }

}

