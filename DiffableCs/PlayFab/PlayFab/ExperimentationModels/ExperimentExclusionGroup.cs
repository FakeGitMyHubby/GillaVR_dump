namespace PlayFab.ExperimentationModels;

public class ExperimentExclusionGroup : PlayFabBaseModel
{
	public string Description; //Field offset: 0x10
	public string ExclusionGroupId; //Field offset: 0x18
	public string Name; //Field offset: 0x20

	public ExperimentExclusionGroup() { }

}

