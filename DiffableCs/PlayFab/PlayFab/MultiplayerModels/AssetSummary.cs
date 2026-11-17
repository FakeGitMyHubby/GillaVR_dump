namespace PlayFab.MultiplayerModels;

public class AssetSummary : PlayFabBaseModel
{
	public string FileName; //Field offset: 0x10
	public Dictionary<string, string> Metadata; //Field offset: 0x18

	public AssetSummary() { }

}

