namespace PlayFab.MultiplayerModels;

public class VmStartupScriptPortRequest : PlayFabBaseModel
{
	public string Name; //Field offset: 0x10
	public ProtocolType Protocol; //Field offset: 0x18

	public VmStartupScriptPortRequest() { }

}

