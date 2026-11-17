namespace PlayFab.MultiplayerModels;

public class GetTitleMultiplayerServersQuotaChangeRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string RequestId; //Field offset: 0x20

	public GetTitleMultiplayerServersQuotaChangeRequest() { }

}

