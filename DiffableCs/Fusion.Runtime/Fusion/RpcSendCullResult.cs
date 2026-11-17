namespace Fusion;

[Obsolete]
public enum RpcSendCullResult : int
{
	NotCulled = null,
	NotInvokableDuringResim = null,
	InsufficientSourceAuthority = null,
	NoActiveConnections = null,
	TargetPlayerUnreachable = null,
	TargetPlayerIsLocalButRpcIsNotInvokableLocally = null,
	PayloadSizeExceeded = null,
}

