namespace PlayFab.MultiplayerModels;

public class UpdateBuildRegionsRequest : PlayFabRequestCommon
{
	public string BuildId; //Field offset: 0x18
	public List<BuildRegionParams> BuildRegions; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28

	public UpdateBuildRegionsRequest() { }

}

