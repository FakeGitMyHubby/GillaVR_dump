namespace PlayFab.ExperimentationModels;

public class StartExperimentRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string ExperimentId; //Field offset: 0x20

	public StartExperimentRequest() { }

}

