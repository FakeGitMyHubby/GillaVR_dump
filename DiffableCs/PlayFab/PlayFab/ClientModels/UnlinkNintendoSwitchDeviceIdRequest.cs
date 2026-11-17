namespace PlayFab.ClientModels;

public class UnlinkNintendoSwitchDeviceIdRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string NintendoSwitchDeviceId; //Field offset: 0x20

	public UnlinkNintendoSwitchDeviceIdRequest() { }

}

