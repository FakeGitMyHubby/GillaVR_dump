namespace PlayFab.ProfilesModels;

public class GetEntityProfilesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<bool> DataAsObject; //Field offset: 0x20
	public List<EntityKey> Entities; //Field offset: 0x28
	public bool IncludeStatistics; //Field offset: 0x30

	public GetEntityProfilesRequest() { }

}

