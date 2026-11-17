namespace PlayFab.ClientModels;

public class SubtractUserVirtualCurrencyRequest : PlayFabRequestCommon
{
	public int Amount; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string VirtualCurrency; //Field offset: 0x28

	public SubtractUserVirtualCurrencyRequest() { }

}

