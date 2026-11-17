namespace PlayFab.MultiplayerModels;

public class DeleteContainerImageRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string ImageName; //Field offset: 0x20

	public DeleteContainerImageRequest() { }

}

