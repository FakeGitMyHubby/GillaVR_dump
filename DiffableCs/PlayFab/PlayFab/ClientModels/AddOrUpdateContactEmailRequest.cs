namespace PlayFab.ClientModels;

public class AddOrUpdateContactEmailRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string EmailAddress; //Field offset: 0x20

	public AddOrUpdateContactEmailRequest() { }

}

