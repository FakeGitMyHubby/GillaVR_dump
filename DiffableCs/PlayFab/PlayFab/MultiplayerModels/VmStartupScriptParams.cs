namespace PlayFab.MultiplayerModels;

public class VmStartupScriptParams : PlayFabBaseModel
{
	public List<VmStartupScriptPortRequestParams> PortRequests; //Field offset: 0x10
	public AssetReferenceParams VmStartupScriptAssetReference; //Field offset: 0x18

	public VmStartupScriptParams() { }

}

