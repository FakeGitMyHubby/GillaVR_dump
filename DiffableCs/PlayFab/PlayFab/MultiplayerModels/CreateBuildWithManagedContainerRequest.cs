namespace PlayFab.MultiplayerModels;

public class CreateBuildWithManagedContainerRequest : PlayFabRequestCommon
{
	public Nullable<bool> AreAssetsReadonly; //Field offset: 0x18
	public string BuildName; //Field offset: 0x20
	public Nullable<ContainerFlavor> ContainerFlavor; //Field offset: 0x28
	public Dictionary<string, string> CustomTags; //Field offset: 0x30
	public List<AssetReferenceParams> GameAssetReferences; //Field offset: 0x38
	public List<GameCertificateReferenceParams> GameCertificateReferences; //Field offset: 0x40
	public List<GameSecretReferenceParams> GameSecretReferences; //Field offset: 0x48
	public string GameWorkingDirectory; //Field offset: 0x50
	public InstrumentationConfiguration InstrumentationConfiguration; //Field offset: 0x58
	public Dictionary<string, string> Metadata; //Field offset: 0x60
	public int MultiplayerServerCountPerVm; //Field offset: 0x68
	public List<Port> Ports; //Field offset: 0x70
	public List<BuildRegionParams> RegionConfigurations; //Field offset: 0x78
	public ServerResourceConstraintParams ServerResourceConstraints; //Field offset: 0x80
	public string StartMultiplayerServerCommand; //Field offset: 0x88
	public Nullable<AzureVmSize> VmSize; //Field offset: 0x90
	public VmStartupScriptParams VmStartupScriptConfiguration; //Field offset: 0x98
	public WindowsCrashDumpConfiguration WindowsCrashDumpConfiguration; //Field offset: 0xA0

	public CreateBuildWithManagedContainerRequest() { }

}

