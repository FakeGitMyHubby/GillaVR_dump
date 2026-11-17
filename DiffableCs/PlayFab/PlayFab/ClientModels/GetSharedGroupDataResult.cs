namespace PlayFab.ClientModels;

public class GetSharedGroupDataResult : PlayFabResultCommon
{
	public Dictionary<string, SharedGroupDataRecord> Data; //Field offset: 0x20
	public List<string> Members; //Field offset: 0x28

	public GetSharedGroupDataResult() { }

}

