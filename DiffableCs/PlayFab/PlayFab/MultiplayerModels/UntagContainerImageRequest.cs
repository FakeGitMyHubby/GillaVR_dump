namespace PlayFab.MultiplayerModels;

public class UntagContainerImageRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string ImageName; //Field offset: 0x20
	public string Tag; //Field offset: 0x28

	public UntagContainerImageRequest() { }

}

