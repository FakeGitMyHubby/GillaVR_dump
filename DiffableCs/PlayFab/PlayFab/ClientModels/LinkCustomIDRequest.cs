namespace PlayFab.ClientModels;

public class LinkCustomIDRequest : PlayFabRequestCommon
{
	public string CustomId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Nullable<bool> ForceLink; //Field offset: 0x28

	public LinkCustomIDRequest() { }

}

