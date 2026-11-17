namespace PlayFab.ProgressionModels;

public class ListStatisticDefinitionsResponse : PlayFabResultCommon
{
	public int PageSize; //Field offset: 0x20
	public string SkipToken; //Field offset: 0x28
	public List<StatisticDefinition> StatisticDefinitions; //Field offset: 0x30

	public ListStatisticDefinitionsResponse() { }

}

