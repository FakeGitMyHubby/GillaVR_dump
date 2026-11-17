namespace PlayFab.ProfilesModels;

public class GetEntityProfileRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<bool> DataAsObject; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public bool IncludeStatistics; //Field offset: 0x30

	public GetEntityProfileRequest() { }

}

