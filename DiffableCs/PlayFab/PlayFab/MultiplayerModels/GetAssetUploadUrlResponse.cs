namespace PlayFab.MultiplayerModels;

public class GetAssetUploadUrlResponse : PlayFabResultCommon
{
	public string AssetUploadUrl; //Field offset: 0x20
	public string FileName; //Field offset: 0x28

	public GetAssetUploadUrlResponse() { }

}

