namespace PlayFab.EconomyModels;

public class CatalogItemReference : PlayFabBaseModel
{
	public Nullable<int> Amount; //Field offset: 0x10
	public string Id; //Field offset: 0x18
	public CatalogPriceOptions PriceOptions; //Field offset: 0x20

	public CatalogItemReference() { }

}

