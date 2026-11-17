namespace PlayFab.ClientModels;

public class LoginWithSteamRequest : PlayFabRequestCommon
{
	public Nullable<bool> CreateAccount; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string EncryptedRequest; //Field offset: 0x28
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x30
	public string PlayerSecret; //Field offset: 0x38
	public string SteamTicket; //Field offset: 0x40
	public Nullable<bool> TicketIsServiceSpecific; //Field offset: 0x48
	public string TitleId; //Field offset: 0x50

	public LoginWithSteamRequest() { }

}

