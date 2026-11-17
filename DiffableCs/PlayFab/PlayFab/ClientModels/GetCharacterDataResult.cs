namespace PlayFab.ClientModels;

public class GetCharacterDataResult : PlayFabResultCommon
{
	public string CharacterId; //Field offset: 0x20
	public Dictionary<string, UserDataRecord> Data; //Field offset: 0x28
	public uint DataVersion; //Field offset: 0x30

	public GetCharacterDataResult() { }

}

