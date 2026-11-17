namespace PlayFab.MultiplayerModels;

public class GetBuildAliasRequest : PlayFabRequestCommon
{
	public string AliasId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20

	public GetBuildAliasRequest() { }

}

