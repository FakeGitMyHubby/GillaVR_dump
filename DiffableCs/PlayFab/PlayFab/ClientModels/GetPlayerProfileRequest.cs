namespace PlayFab.ClientModels;

public class GetPlayerProfileRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string PlayFabId; //Field offset: 0x20
	public PlayerProfileViewConstraints ProfileConstraints; //Field offset: 0x28

	public GetPlayerProfileRequest() { }

}

