namespace PlayFab.AddonModels;

public class CreateOrUpdateNintendoRequest : PlayFabRequestCommon
{
	public string ApplicationID; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public List<NintendoEnvironment> Environments; //Field offset: 0x30
	public Nullable<bool> ErrorIfExists; //Field offset: 0x38
	public List<NintendoEnvironment> SubscriptionEnvironments; //Field offset: 0x40

	public CreateOrUpdateNintendoRequest() { }

}

