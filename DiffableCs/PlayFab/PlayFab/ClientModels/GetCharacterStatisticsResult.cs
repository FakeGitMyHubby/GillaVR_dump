namespace PlayFab.ClientModels;

public class GetCharacterStatisticsResult : PlayFabResultCommon
{
	public Dictionary<string, int> CharacterStatistics; //Field offset: 0x20

	public GetCharacterStatisticsResult() { }

}

