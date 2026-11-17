namespace PlayFab.AddonModels;

public class CreateOrUpdateSteamRequest : PlayFabRequestCommon
{
	public string ApplicationId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Nullable<bool> EnforceServiceSpecificTickets; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public Nullable<bool> ErrorIfExists; //Field offset: 0x38
	public string SecretKey; //Field offset: 0x40
	public Nullable<bool> UseSandbox; //Field offset: 0x48

	public CreateOrUpdateSteamRequest() { }

}

