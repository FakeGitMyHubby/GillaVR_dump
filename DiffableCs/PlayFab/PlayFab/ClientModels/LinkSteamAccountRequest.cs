namespace PlayFab.ClientModels;

public class LinkSteamAccountRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<bool> ForceLink; //Field offset: 0x20
	public string SteamTicket; //Field offset: 0x28
	public Nullable<bool> TicketIsServiceSpecific; //Field offset: 0x30

	public LinkSteamAccountRequest() { }

}

