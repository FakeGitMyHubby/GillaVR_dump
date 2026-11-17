namespace Fusion;

[Flags]
public enum RpcLocalInvokeResult : int
{
	Invoked = null,
	NotInvokableLocally = null,
	NotInvokableDuringResim = null,
	InsufficientSourceAuthority = null,
	InsufficientTargetAuthority = null,
	TargetPlayerIsNotLocal = null,
	PayloadSizeExceeded = null,
	Forwarded = null,
	TagetPlayerIsNotLocal = null,
}

