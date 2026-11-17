namespace PlayFab.ClientModels;

public class AddUsernamePasswordRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Email; //Field offset: 0x20
	public string Password; //Field offset: 0x28
	public string Username; //Field offset: 0x30

	public AddUsernamePasswordRequest() { }

}

