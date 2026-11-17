namespace Fusion;

[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct NetworkRunnerDebugRpcEvent
{
	public readonly NetworkRunnerDebugRpcEventType EventType; //Field offset: 0x0
	public readonly Tick Tick; //Field offset: 0x4
	public readonly NetworkRunner Runner; //Field offset: 0x8
	public readonly NetworkBehaviour Behaviour; //Field offset: 0x10
	public readonly MethodBase MethodBase; //Field offset: 0x18
	public readonly int SentBytes; //Field offset: 0x20
	public readonly PlayerRef SourcePlayer; //Field offset: 0x24
	public readonly Nullable<PlayerRef> TargetPlayer; //Field offset: 0x28
	public readonly Nullable<RpcInvokeInfo> LocalInvokeInfo; //Field offset: 0x30

	internal NetworkRunnerDebugRpcEvent(NetworkRunner runner, NetworkBehaviour behaviour, Tick tick, MethodBase methodBase, int sentBytes, PlayerRef sourcePlayer, Nullable<PlayerRef> targetPlayer, Nullable<RpcInvokeInfo> localInvokeInfo = null) { }

	internal static NetworkRunnerDebugRpcEvent FromLocalCall(object runnerOrBehaviour, MethodBase method, RpcInvokeInfo invokeInfo, RpcHostMode hostMode, PlayerRef target) { }

	internal static NetworkRunnerDebugRpcEvent FromRemoteCall(in RpcInvokeContext context, MethodBase method, RpcHostMode hostMode) { }

	private static ValueTuple<NetworkRunner, NetworkBehaviour> ResolveRunner(object runnerOrBehaviour) { }

	public override string ToString() { }

}

