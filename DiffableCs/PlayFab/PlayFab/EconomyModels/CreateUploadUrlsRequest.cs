namespace PlayFab.EconomyModels;

public class CreateUploadUrlsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<UploadInfo> Files; //Field offset: 0x20

	public CreateUploadUrlsRequest() { }

}

