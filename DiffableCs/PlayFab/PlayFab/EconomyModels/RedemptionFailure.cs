namespace PlayFab.EconomyModels;

public class RedemptionFailure : PlayFabBaseModel
{
	public string FailureCode; //Field offset: 0x10
	public string FailureDetails; //Field offset: 0x18
	public string MarketplaceAlternateId; //Field offset: 0x20
	public string MarketplaceTransactionId; //Field offset: 0x28

	public RedemptionFailure() { }

}

