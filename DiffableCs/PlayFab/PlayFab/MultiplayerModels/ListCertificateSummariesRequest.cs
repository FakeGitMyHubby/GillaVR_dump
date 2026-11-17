namespace PlayFab.MultiplayerModels;

public class ListCertificateSummariesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<int> PageSize; //Field offset: 0x20
	public string SkipToken; //Field offset: 0x28

	public ListCertificateSummariesRequest() { }

}

