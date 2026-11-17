namespace PlayFab.ClientModels;

public class StoreItem : PlayFabBaseModel
{
	public object CustomData; //Field offset: 0x10
	public Nullable<uint> DisplayPosition; //Field offset: 0x18
	public string ItemId; //Field offset: 0x20
	public Dictionary<string, uint> RealCurrencyPrices; //Field offset: 0x28
	public Dictionary<string, uint> VirtualCurrencyPrices; //Field offset: 0x30

	public StoreItem() { }

}

