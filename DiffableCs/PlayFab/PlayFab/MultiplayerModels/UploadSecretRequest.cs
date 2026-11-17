namespace PlayFab.MultiplayerModels;

public class UploadSecretRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<bool> ForceUpdate; //Field offset: 0x20
	public Secret GameSecret; //Field offset: 0x28

	public UploadSecretRequest() { }

}

