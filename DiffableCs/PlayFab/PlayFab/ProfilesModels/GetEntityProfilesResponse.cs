namespace PlayFab.ProfilesModels;

public class GetEntityProfilesResponse : PlayFabResultCommon
{
	public List<EntityProfileBody> Profiles; //Field offset: 0x20

	public GetEntityProfilesResponse() { }

}

