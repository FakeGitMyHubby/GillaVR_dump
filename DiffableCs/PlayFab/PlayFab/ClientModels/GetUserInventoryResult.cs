namespace PlayFab.ClientModels;

public class GetUserInventoryResult : PlayFabResultCommon
{
	public List<ItemInstance> Inventory; //Field offset: 0x20
	public Dictionary<string, int> VirtualCurrency; //Field offset: 0x28
	public Dictionary<string, VirtualCurrencyRechargeTime> VirtualCurrencyRechargeTimes; //Field offset: 0x30

	public GetUserInventoryResult() { }

}

