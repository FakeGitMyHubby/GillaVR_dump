namespace PlayFab.ClientModels;

public class GetPlayerSegmentsResult : PlayFabResultCommon
{
	public List<GetSegmentResult> Segments; //Field offset: 0x20

	public GetPlayerSegmentsResult() { }

}

