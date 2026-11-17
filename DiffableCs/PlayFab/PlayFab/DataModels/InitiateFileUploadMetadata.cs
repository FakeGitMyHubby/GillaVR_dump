namespace PlayFab.DataModels;

public class InitiateFileUploadMetadata : PlayFabBaseModel
{
	public string FileName; //Field offset: 0x10
	public string UploadUrl; //Field offset: 0x18

	public InitiateFileUploadMetadata() { }

}

