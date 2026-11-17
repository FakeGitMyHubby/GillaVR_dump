namespace PlayFab.MultiplayerModels;

public class CoreCapacityChange : PlayFabBaseModel
{
	public int NewCoreLimit; //Field offset: 0x10
	public string Region; //Field offset: 0x18
	public AzureVmFamily VmFamily; //Field offset: 0x20

	public CoreCapacityChange() { }

}

