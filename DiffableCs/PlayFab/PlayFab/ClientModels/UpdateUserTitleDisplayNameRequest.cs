namespace PlayFab.ClientModels;

public class UpdateUserTitleDisplayNameRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string DisplayName; //Field offset: 0x20

	public UpdateUserTitleDisplayNameRequest() { }

}

