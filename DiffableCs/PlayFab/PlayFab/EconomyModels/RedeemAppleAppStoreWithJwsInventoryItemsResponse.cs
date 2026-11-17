namespace PlayFab.EconomyModels;

public class RedeemAppleAppStoreWithJwsInventoryItemsResponse : PlayFabResultCommon
{
	public List<RedemptionFailure> Failed; //Field offset: 0x20
	public List<RedemptionSuccess> Succeeded; //Field offset: 0x28
	public List<string> TransactionIds; //Field offset: 0x30

	public RedeemAppleAppStoreWithJwsInventoryItemsResponse() { }

}

