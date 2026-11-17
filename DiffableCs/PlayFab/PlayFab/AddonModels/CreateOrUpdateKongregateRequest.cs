namespace PlayFab.AddonModels;

public class CreateOrUpdateKongregateRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public Nullable<bool> ErrorIfExists; //Field offset: 0x28
	public string SecretAPIKey; //Field offset: 0x30

	public CreateOrUpdateKongregateRequest() { }

}

