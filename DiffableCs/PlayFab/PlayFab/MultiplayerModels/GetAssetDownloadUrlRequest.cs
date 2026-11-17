namespace PlayFab.MultiplayerModels;

public class GetAssetDownloadUrlRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string FileName; //Field offset: 0x20

	public GetAssetDownloadUrlRequest() { }

}

