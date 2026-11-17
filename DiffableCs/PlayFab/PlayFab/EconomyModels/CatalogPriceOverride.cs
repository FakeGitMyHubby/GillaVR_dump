namespace PlayFab.EconomyModels;

public class CatalogPriceOverride : PlayFabBaseModel
{
	public List<CatalogPriceAmountOverride> Amounts; //Field offset: 0x10

	public CatalogPriceOverride() { }

}

