namespace PlayFab.ClientModels;

public class LinkXboxAccountRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<bool> ForceLink; //Field offset: 0x20
	public string XboxToken; //Field offset: 0x28

	public LinkXboxAccountRequest() { }

}

