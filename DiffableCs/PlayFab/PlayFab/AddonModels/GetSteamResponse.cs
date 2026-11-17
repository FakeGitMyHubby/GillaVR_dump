namespace PlayFab.AddonModels;

public class GetSteamResponse : PlayFabResultCommon
{
	public string ApplicationId; //Field offset: 0x20
	public bool Created; //Field offset: 0x28
	public Nullable<bool> EnforceServiceSpecificTickets; //Field offset: 0x29
	public Nullable<bool> UseSandbox; //Field offset: 0x2B

	public GetSteamResponse() { }

}

