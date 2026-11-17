namespace Fusion;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct RpcBuilder : Action<Speaker>
{
	public readonly Simulation Simulation; //Field offset: 0x0
	internal readonly RpcMeta RpcMeta; //Field offset: 0x8
	public readonly int PayloadNumBytes; //Field offset: 0x38
	private NetworkBehaviour _targetBehaviour; //Field offset: 0x40
	private PlayerRef _targetPlayer; //Field offset: 0x48
	private int _localAuthorityMask; //Field offset: 0x4C
	private PooledList<SimulationConnection> _connections; //Field offset: 0x50
	private SimulationMessage _msg; //Field offset: 0x70

	internal RpcBuilder(Simulation simulation, RpcMeta rpcMeta, int payloadBytes, NetworkBehaviour targetBehaviour, PlayerRef targetPlayer) { }

	private RpcLocalInvokeResult CheckLocalInvoke() { }

	private RpcSendMessageResult CheckSend(out RpcDataWriter writer) { }

	private RpcDataWriter CreateReaderWriter() { }

	public void Dispose() { }

	private SimulationMessageHeader MakeHeader() { }

	public RpcInvokeInfo Prepare(out RpcDataWriter writer) { }

	public int Send() { }

}

