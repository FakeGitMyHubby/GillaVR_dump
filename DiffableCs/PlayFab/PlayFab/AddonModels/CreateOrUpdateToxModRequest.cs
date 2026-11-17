namespace PlayFab.AddonModels;

public class CreateOrUpdateToxModRequest : PlayFabRequestCommon
{
	public string AccountId; //Field offset: 0x18
	public string AccountKey; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public bool Enabled; //Field offset: 0x30
	public EntityKey Entity; //Field offset: 0x38
	public Nullable<bool> ErrorIfExists; //Field offset: 0x40

	public CreateOrUpdateToxModRequest() { }

}

