namespace PlayFab.MultiplayerModels;

public class GetBuildRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20

	public GetBuildRequest() { }

}

