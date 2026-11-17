namespace PlayFab.ClientModels;

public class GetCharacterInventoryResult : PlayFabResultCommon
{
	public string CharacterId; //Field offset: 0x20
	public List<ItemInstance> Inventory; //Field offset: 0x28
	public Dictionary<string, int> VirtualCurrency; //Field offset: 0x30
	public Dictionary<string, VirtualCurrencyRechargeTime> VirtualCurrencyRechargeTimes; //Field offset: 0x38

	public GetCharacterInventoryResult() { }

}

