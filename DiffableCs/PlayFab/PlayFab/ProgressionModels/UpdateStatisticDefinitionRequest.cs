namespace PlayFab.ProgressionModels;

public class UpdateStatisticDefinitionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public StatisticsEventEmissionConfig EventEmissionConfig; //Field offset: 0x20
	public string Name; //Field offset: 0x28
	public VersionConfiguration VersionConfiguration; //Field offset: 0x30

	public UpdateStatisticDefinitionRequest() { }

}

