namespace PlayFab.EconomyModels;

public class GetItemReviewsResponse : PlayFabResultCommon
{
	public string ContinuationToken; //Field offset: 0x20
	public List<Review> Reviews; //Field offset: 0x28

	public GetItemReviewsResponse() { }

}

