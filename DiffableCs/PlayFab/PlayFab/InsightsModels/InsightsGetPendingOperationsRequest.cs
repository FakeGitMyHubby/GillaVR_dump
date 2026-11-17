namespace PlayFab.InsightsModels;

public class InsightsGetPendingOperationsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string OperationType; //Field offset: 0x20

	public InsightsGetPendingOperationsRequest() { }

}

