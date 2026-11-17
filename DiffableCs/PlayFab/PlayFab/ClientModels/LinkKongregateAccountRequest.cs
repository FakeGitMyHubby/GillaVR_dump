namespace PlayFab.ClientModels;

public class LinkKongregateAccountRequest : PlayFabRequestCommon
{
	public string AuthTicket; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Nullable<bool> ForceLink; //Field offset: 0x28
	public string KongregateId; //Field offset: 0x30

	public LinkKongregateAccountRequest() { }

}

