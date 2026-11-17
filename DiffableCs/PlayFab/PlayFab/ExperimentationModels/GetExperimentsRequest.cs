namespace PlayFab.ExperimentationModels;

public class GetExperimentsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18

	public GetExperimentsRequest() { }

}

