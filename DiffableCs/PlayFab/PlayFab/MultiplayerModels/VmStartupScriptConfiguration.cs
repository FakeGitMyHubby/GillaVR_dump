namespace PlayFab.MultiplayerModels;

public class VmStartupScriptConfiguration : PlayFabBaseModel
{
	public List<VmStartupScriptPortRequest> PortRequests; //Field offset: 0x10
	public AssetReference VmStartupScriptAssetReference; //Field offset: 0x18

	public VmStartupScriptConfiguration() { }

}

