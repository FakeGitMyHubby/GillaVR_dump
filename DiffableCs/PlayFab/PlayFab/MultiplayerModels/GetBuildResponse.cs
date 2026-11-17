namespace PlayFab.MultiplayerModels;

public class GetBuildResponse : PlayFabResultCommon
{
	public Nullable<bool> AreAssetsReadonly; //Field offset: 0x20
	public string BuildId; //Field offset: 0x28
	public string BuildName; //Field offset: 0x30
	public string BuildStatus; //Field offset: 0x38
	public Nullable<ContainerFlavor> ContainerFlavor; //Field offset: 0x40
	public string ContainerRunCommand; //Field offset: 0x48
	public Nullable<DateTime> CreationTime; //Field offset: 0x50
	public ContainerImageReference CustomGameContainerImage; //Field offset: 0x60
	public List<AssetReference> GameAssetReferences; //Field offset: 0x68
	public List<GameCertificateReference> GameCertificateReferences; //Field offset: 0x70
	public List<GameSecretReference> GameSecretReferences; //Field offset: 0x78
	public InstrumentationConfiguration InstrumentationConfiguration; //Field offset: 0x80
	public Dictionary<string, string> Metadata; //Field offset: 0x88
	public int MultiplayerServerCountPerVm; //Field offset: 0x90
	public string OsPlatform; //Field offset: 0x98
	public List<Port> Ports; //Field offset: 0xA0
	public List<BuildRegion> RegionConfigurations; //Field offset: 0xA8
	public ServerResourceConstraintParams ServerResourceConstraints; //Field offset: 0xB0
	public string ServerType; //Field offset: 0xB8
	public string StartMultiplayerServerCommand; //Field offset: 0xC0
	public Nullable<AzureVmSize> VmSize; //Field offset: 0xC8
	public VmStartupScriptConfiguration VmStartupScriptConfiguration; //Field offset: 0xD0

	public GetBuildResponse() { }

}

