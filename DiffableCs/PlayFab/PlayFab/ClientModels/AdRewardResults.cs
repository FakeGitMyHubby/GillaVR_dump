namespace PlayFab.ClientModels;

public class AdRewardResults : PlayFabBaseModel
{
	public List<AdRewardItemGranted> GrantedItems; //Field offset: 0x10
	public Dictionary<string, int> GrantedVirtualCurrencies; //Field offset: 0x18
	public Dictionary<string, int> IncrementedStatistics; //Field offset: 0x20

	public AdRewardResults() { }

}

