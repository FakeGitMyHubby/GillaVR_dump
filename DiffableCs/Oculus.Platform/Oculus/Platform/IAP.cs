namespace Oculus.Platform;

public static class IAP
{

	public static Request ConsumePurchase(string sku) { }

	public static Request<BillingPlanList> GetNextBillingPlanListPage(BillingPlanList list) { }

	public static Request<ProductList> GetNextProductListPage(ProductList list) { }

	public static Request<PurchaseList> GetNextPurchaseListPage(PurchaseList list) { }

	public static Request<TrialOfferList> GetNextTrialOfferListPage(TrialOfferList list) { }

	public static Request<BillingPlanList> GetPreviousBillingPlanListPage(BillingPlanList list) { }

	public static Request<ProductList> GetPreviousProductListPage(ProductList list) { }

	public static Request<PurchaseList> GetPreviousPurchaseListPage(PurchaseList list) { }

	public static Request<TrialOfferList> GetPreviousTrialOfferListPage(TrialOfferList list) { }

	public static Request<ProductList> GetProductsBySKU(string[] skus) { }

	public static Request<PurchaseList> GetViewerPurchases() { }

	public static Request<PurchaseList> GetViewerPurchasesDurableCache() { }

	public static Request<Purchase> LaunchCheckoutFlow(string sku) { }

}

