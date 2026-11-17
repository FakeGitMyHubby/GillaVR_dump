namespace PlayFab.EconomyModels;

public class CatalogPriceAmountOverride : PlayFabBaseModel
{
	public Nullable<int> FixedValue; //Field offset: 0x10
	public string ItemId; //Field offset: 0x18
	public Nullable<double> Multiplier; //Field offset: 0x20

	public CatalogPriceAmountOverride() { }

}

