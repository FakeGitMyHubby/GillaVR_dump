namespace PlayFab.EconomyModels;

public class TransactionRedeemDetails : PlayFabBaseModel
{
	public string Marketplace; //Field offset: 0x10
	public string MarketplaceTransactionId; //Field offset: 0x18
	public string OfferId; //Field offset: 0x20

	public TransactionRedeemDetails() { }

}

