namespace PlayFab.AddonModels;

public class GetNintendoResponse : PlayFabResultCommon
{
	public string ApplicationID; //Field offset: 0x20
	public bool Created; //Field offset: 0x28
	public List<NintendoEnvironment> Environments; //Field offset: 0x30
	public List<NintendoEnvironment> SecondarySubscriptionEnvironments; //Field offset: 0x38
	public List<NintendoEnvironment> SubscriptionEnvironments; //Field offset: 0x40

	public GetNintendoResponse() { }

}

