namespace PlayFab.MultiplayerModels;

public class UpdateBuildRegionRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public BuildRegionParams BuildRegion; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28

	public UpdateBuildRegionRequest() { }

}

