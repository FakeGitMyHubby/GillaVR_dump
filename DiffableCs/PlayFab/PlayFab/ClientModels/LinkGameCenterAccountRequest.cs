namespace PlayFab.ClientModels;

public class LinkGameCenterAccountRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<bool> ForceLink; //Field offset: 0x20
	public string GameCenterId; //Field offset: 0x28
	public string PublicKeyUrl; //Field offset: 0x30
	public string Salt; //Field offset: 0x38
	public string Signature; //Field offset: 0x40
	public string Timestamp; //Field offset: 0x48

	public LinkGameCenterAccountRequest() { }

}

