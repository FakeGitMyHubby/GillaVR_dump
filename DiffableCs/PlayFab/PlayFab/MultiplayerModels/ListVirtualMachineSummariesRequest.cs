namespace PlayFab.MultiplayerModels;

public class ListVirtualMachineSummariesRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Nullable<int> PageSize; //Field offset: 0x28
	public string Region; //Field offset: 0x30
	public string SkipToken; //Field offset: 0x38

	public ListVirtualMachineSummariesRequest() { }

}

