namespace PlayFab.EconomyModels;

public class RedemptionSuccess : PlayFabBaseModel
{
	public Nullable<DateTime> ExpirationTimestamp; //Field offset: 0x10
	public string MarketplaceAlternateId; //Field offset: 0x20
	public string MarketplaceTransactionId; //Field offset: 0x28
	public DateTime SuccessTimestamp; //Field offset: 0x30

	public RedemptionSuccess() { }

}

