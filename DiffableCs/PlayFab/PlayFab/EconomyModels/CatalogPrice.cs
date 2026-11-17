namespace PlayFab.EconomyModels;

public class CatalogPrice : PlayFabBaseModel
{
	public List<CatalogPriceAmount> Amounts; //Field offset: 0x10
	public Nullable<int> UnitAmount; //Field offset: 0x18
	public Nullable<double> UnitDurationInSeconds; //Field offset: 0x20

	public CatalogPrice() { }

}

