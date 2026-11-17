namespace PlayFab.ProfilesModels;

public class SetEntityProfilePolicyRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public List<EntityPermissionStatement> Statements; //Field offset: 0x28

	public SetEntityProfilePolicyRequest() { }

}

