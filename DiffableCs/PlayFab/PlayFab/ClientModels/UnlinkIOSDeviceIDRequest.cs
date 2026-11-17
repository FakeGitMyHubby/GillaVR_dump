namespace PlayFab.ClientModels;

public class UnlinkIOSDeviceIDRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string DeviceId; //Field offset: 0x20

	public UnlinkIOSDeviceIDRequest() { }

}

