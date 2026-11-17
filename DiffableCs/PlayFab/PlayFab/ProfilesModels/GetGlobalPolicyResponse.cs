namespace PlayFab.ProfilesModels;

public class GetGlobalPolicyResponse : PlayFabResultCommon
{
	public List<EntityPermissionStatement> Permissions; //Field offset: 0x20

	public GetGlobalPolicyResponse() { }

}

