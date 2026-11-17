namespace PlayFab.ProfilesModels;

public class SetGlobalPolicyRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<EntityPermissionStatement> Permissions; //Field offset: 0x20

	public SetGlobalPolicyRequest() { }

}

