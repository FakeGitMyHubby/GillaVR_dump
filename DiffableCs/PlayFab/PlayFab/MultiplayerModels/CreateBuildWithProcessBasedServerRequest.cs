namespace PlayFab.MultiplayerModels;

public class CreateBuildWithProcessBasedServerRequest : PlayFabRequestCommon
{
	public Nullable<bool> AreAssetsReadonly; //Field offset: 0x18
	public string BuildName; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public List<AssetReferenceParams> GameAssetReferences; //Field offset: 0x30
	public List<GameCertificateReferenceParams> GameCertificateReferences; //Field offset: 0x38
	public List<GameSecretReferenceParams> GameSecretReferences; //Field offset: 0x40
	public string GameWorkingDirectory; //Field offset: 0x48
	public InstrumentationConfiguration InstrumentationConfiguration; //Field offset: 0x50
	public Nullable<bool> IsOSPreview; //Field offset: 0x58
	public LinuxInstrumentationConfiguration LinuxInstrumentationConfiguration; //Field offset: 0x60
	public Dictionary<string, string> Metadata; //Field offset: 0x68
	public int MultiplayerServerCountPerVm; //Field offset: 0x70
	public string OsPlatform; //Field offset: 0x78
	public List<Port> Ports; //Field offset: 0x80
	public List<BuildRegionParams> RegionConfigurations; //Field offset: 0x88
	public string StartMultiplayerServerCommand; //Field offset: 0x90
	public Nullable<AzureVmSize> VmSize; //Field offset: 0x98
	public VmStartupScriptParams VmStartupScriptConfiguration; //Field offset: 0xA0

	public CreateBuildWithProcessBasedServerRequest() { }

}

