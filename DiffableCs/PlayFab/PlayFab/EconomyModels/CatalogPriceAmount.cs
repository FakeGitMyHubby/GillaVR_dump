namespace PlayFab.EconomyModels;

public class CatalogPriceAmount : PlayFabBaseModel
{
	public int Amount; //Field offset: 0x10
	public string ItemId; //Field offset: 0x18

	public CatalogPriceAmount() { }

}

