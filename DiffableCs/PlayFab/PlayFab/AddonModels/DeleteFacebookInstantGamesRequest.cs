namespace PlayFab.AddonModels;

public class DeleteFacebookInstantGamesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20

	public DeleteFacebookInstantGamesRequest() { }

}

