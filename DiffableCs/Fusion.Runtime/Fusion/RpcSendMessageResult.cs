namespace Fusion;

[Flags]
public enum RpcSendMessageResult : int
{
	Sent = null,
	SentToServerForForwarding = null,
	SentToTargetClient = null,
	SentBroadcast = null,
	TargetObjectNotInPlayerInterest = null,
	TargetPlayerNotAvailable = null,
	NotInvokableDuringResim = null,
	PayloadSizeExceeded = null,
	InsufficientSourceAuthority = null,
	TargetPlayerIsLocalPlayer = null,
	NoActiveConnections = null,
	InsufficientTargetAuthority = null,
	NoConnectionsWithAuthorityOrInterest = null,
	MaskSent = null,
	MaskNotSent = null,
	MaskBroadcast = null,
	MaskCulled = null,
	NotSentTargetObjectNotConfirmed = null,
	NotSentTargetObjectNotInPlayerInterest = null,
	NotSentTargetClientNotAvailable = null,
	NotSentBroadcastNoActiveConnections = null,
	NotSentBroadcastNoConfirmedNorInterestedClients = null,
}

