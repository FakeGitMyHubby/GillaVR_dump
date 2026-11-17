namespace PlayFab.ClientModels;

public class LinkFacebookInstantGamesIdRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string FacebookInstantGamesSignature; //Field offset: 0x20
	public Nullable<bool> ForceLink; //Field offset: 0x28

	public LinkFacebookInstantGamesIdRequest() { }

}

