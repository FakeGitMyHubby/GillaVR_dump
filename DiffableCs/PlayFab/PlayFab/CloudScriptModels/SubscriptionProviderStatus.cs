namespace PlayFab.CloudScriptModels;

public enum SubscriptionProviderStatus : int
{
	NoError = null,
	Cancelled = null,
	UnknownError = null,
	BillingError = null,
	ProductUnavailable = null,
	CustomerDidNotAcceptPriceChange = null,
	FreeTrial = null,
	PaymentPending = null,
}

