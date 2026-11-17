namespace PlayFab.MultiplayerModels;

public class DeleteBuildRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20

	public DeleteBuildRequest() { }

}

