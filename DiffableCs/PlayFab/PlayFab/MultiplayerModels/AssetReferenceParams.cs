namespace PlayFab.MultiplayerModels;

public class AssetReferenceParams : PlayFabBaseModel
{
	public string FileName; //Field offset: 0x10
	public string MountPath; //Field offset: 0x18

	public AssetReferenceParams() { }

}

