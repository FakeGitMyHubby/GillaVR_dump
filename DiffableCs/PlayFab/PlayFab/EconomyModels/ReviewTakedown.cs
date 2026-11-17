namespace PlayFab.EconomyModels;

public class ReviewTakedown : PlayFabBaseModel
{
	public CatalogAlternateId AlternateId; //Field offset: 0x10
	public string ItemId; //Field offset: 0x18
	public string ReviewId; //Field offset: 0x20

	public ReviewTakedown() { }

}

