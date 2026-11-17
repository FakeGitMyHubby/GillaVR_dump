namespace PlayFab.EconomyModels;

public class RedeemMicrosoftStoreInventoryItemsRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string XboxToken; //Field offset: 0x30

	public RedeemMicrosoftStoreInventoryItemsRequest() { }

}

