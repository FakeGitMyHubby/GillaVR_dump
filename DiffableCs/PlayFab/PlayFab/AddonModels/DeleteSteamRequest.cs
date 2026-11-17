namespace PlayFab.AddonModels;

public class DeleteSteamRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20

	public DeleteSteamRequest() { }

}

