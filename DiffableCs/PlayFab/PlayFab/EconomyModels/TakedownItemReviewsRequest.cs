namespace PlayFab.EconomyModels;

public class TakedownItemReviewsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<ReviewTakedown> Reviews; //Field offset: 0x20

	public TakedownItemReviewsRequest() { }

}

