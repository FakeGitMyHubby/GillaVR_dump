namespace PlayFab.MultiplayerModels;

public class UnsubscribeFromLobbyResourceRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey EntityKey; //Field offset: 0x20
	public string PubSubConnectionHandle; //Field offset: 0x28
	public string ResourceId; //Field offset: 0x30
	public uint SubscriptionVersion; //Field offset: 0x38
	public SubscriptionType Type; //Field offset: 0x3C

	public UnsubscribeFromLobbyResourceRequest() { }

}

