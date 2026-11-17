namespace PlayFab.MultiplayerModels;

public class GetAssetDownloadUrlResponse : PlayFabResultCommon
{
	public string AssetDownloadUrl; //Field offset: 0x20
	public string FileName; //Field offset: 0x28

	public GetAssetDownloadUrlResponse() { }

}

