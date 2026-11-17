namespace PlayFab.MultiplayerModels;

public class UpdateBuildNameRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public string BuildName; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28

	public UpdateBuildNameRequest() { }

}

