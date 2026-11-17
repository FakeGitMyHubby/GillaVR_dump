namespace PlayFab.ExperimentationModels;

public class GetTreatmentAssignmentRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20

	public GetTreatmentAssignmentRequest() { }

}

