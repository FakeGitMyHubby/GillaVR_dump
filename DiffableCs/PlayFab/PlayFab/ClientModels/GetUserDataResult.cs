namespace PlayFab.ClientModels;

public class GetUserDataResult : PlayFabResultCommon
{
	public Dictionary<string, UserDataRecord> Data; //Field offset: 0x20
	public uint DataVersion; //Field offset: 0x28

	public GetUserDataResult() { }

}

