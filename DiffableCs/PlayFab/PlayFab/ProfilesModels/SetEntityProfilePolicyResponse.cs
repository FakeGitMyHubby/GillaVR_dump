namespace PlayFab.ProfilesModels;

public class SetEntityProfilePolicyResponse : PlayFabResultCommon
{
	public List<EntityPermissionStatement> Permissions; //Field offset: 0x20

	public SetEntityProfilePolicyResponse() { }

}

