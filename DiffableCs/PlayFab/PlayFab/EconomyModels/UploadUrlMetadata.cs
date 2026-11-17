namespace PlayFab.EconomyModels;

public class UploadUrlMetadata : PlayFabBaseModel
{
	public string FileName; //Field offset: 0x10
	public string Id; //Field offset: 0x18
	public string Url; //Field offset: 0x20

	public UploadUrlMetadata() { }

}

