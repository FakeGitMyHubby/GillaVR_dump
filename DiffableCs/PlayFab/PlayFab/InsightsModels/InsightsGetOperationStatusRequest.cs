namespace PlayFab.InsightsModels;

public class InsightsGetOperationStatusRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string OperationId; //Field offset: 0x20

	public InsightsGetOperationStatusRequest() { }

}

