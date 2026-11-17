namespace PlayFab.ClientModels;

public class RewardAdActivityRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string PlacementId; //Field offset: 0x20
	public string RewardId; //Field offset: 0x28

	public RewardAdActivityRequest() { }

}

