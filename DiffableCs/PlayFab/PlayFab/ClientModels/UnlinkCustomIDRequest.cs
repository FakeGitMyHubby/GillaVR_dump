namespace PlayFab.ClientModels;

public class UnlinkCustomIDRequest : PlayFabRequestCommon
{
	public string CustomId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20

	public UnlinkCustomIDRequest() { }

}

