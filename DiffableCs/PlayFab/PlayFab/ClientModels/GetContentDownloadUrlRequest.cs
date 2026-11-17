namespace PlayFab.ClientModels;

public class GetContentDownloadUrlRequest : PlayFabRequestCommon
{
	public string HttpMethod; //Field offset: 0x18
	public string Key; //Field offset: 0x20
	public Nullable<bool> ThruCDN; //Field offset: 0x28

	public GetContentDownloadUrlRequest() { }

}

