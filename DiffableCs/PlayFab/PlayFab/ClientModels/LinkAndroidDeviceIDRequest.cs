namespace PlayFab.ClientModels;

public class LinkAndroidDeviceIDRequest : PlayFabRequestCommon
{
	public string AndroidDevice; //Field offset: 0x18
	public string AndroidDeviceId; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public Nullable<bool> ForceLink; //Field offset: 0x30
	public string OS; //Field offset: 0x38

	public LinkAndroidDeviceIDRequest() { }

}

