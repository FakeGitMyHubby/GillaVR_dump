namespace PlayFab.MultiplayerModels;

public class VmStartupScriptPortRequestParams : PlayFabBaseModel
{
	public string Name; //Field offset: 0x10
	public ProtocolType Protocol; //Field offset: 0x18

	public VmStartupScriptPortRequestParams() { }

}

