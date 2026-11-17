namespace PlayFab.ExperimentationModels;

public class GetExperimentsResult : PlayFabResultCommon
{
	public List<Experiment> Experiments; //Field offset: 0x20

	public GetExperimentsResult() { }

}

