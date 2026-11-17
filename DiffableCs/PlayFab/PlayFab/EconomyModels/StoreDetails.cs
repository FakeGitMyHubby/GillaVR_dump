namespace PlayFab.EconomyModels;

public class StoreDetails : PlayFabBaseModel
{
	public FilterOptions FilterOptions; //Field offset: 0x10
	public Permissions Permissions; //Field offset: 0x18
	public CatalogPriceOptionsOverride PriceOptionsOverride; //Field offset: 0x20

	public StoreDetails() { }

}

