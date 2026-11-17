namespace PlayFab.ClientModels;

public class UpdateCharacterStatisticsRequest : PlayFabRequestCommon
{
	public string CharacterId; //Field offset: 0x18
	public Dictionary<string, int> CharacterStatistics; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28

	public UpdateCharacterStatisticsRequest() { }

}

