namespace PlayFab.InsightsModels;

public class InsightsGetPendingOperationsResponse : PlayFabResultCommon
{
	public List<InsightsGetOperationStatusResponse> PendingOperations; //Field offset: 0x20

	public InsightsGetPendingOperationsResponse() { }

}

