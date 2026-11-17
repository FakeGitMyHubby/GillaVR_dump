namespace PlayFab.MultiplayerModels;

public enum DirectPeerConnectivityOptions : int
{
	None = null,
	SamePlatformType = null,
	DifferentPlatformType = null,
	AnyPlatformType = null,
	SameEntityLoginProvider = null,
	DifferentEntityLoginProvider = null,
	AnyEntityLoginProvider = null,
	AnyPlatformTypeAndEntityLoginProvider = null,
	OnlyServers = null,
}

