namespace PlayFab.EconomyModels;

public class ReviewConfig : PlayFabBaseModel
{
	public List<CategoryRatingConfig> CategoryRatings; //Field offset: 0x10

	public ReviewConfig() { }

}

