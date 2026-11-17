namespace PlayFab.ClientModels;

public class UnlinkAndroidDeviceIDRequest : PlayFabRequestCommon
{
	public string AndroidDeviceId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20

	public UnlinkAndroidDeviceIDRequest() { }

}

