namespace PlayFab.ClientModels;

public class LinkAppleRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<bool> ForceLink; //Field offset: 0x20
	public string IdentityToken; //Field offset: 0x28

	public LinkAppleRequest() { }

}

