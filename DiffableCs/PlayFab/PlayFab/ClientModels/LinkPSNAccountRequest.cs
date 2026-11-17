namespace PlayFab.ClientModels;

public class LinkPSNAccountRequest : PlayFabRequestCommon
{
	public string AuthCode; //Field offset: 0x18
	public string AuthVersion; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public Nullable<bool> ForceLink; //Field offset: 0x30
	public Nullable<int> IssuerId; //Field offset: 0x34
	public string RedirectUri; //Field offset: 0x40

	public LinkPSNAccountRequest() { }

}

