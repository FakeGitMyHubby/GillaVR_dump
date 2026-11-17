namespace PlayFab.AddonModels;

public class ConfigurePSNEventStreamsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public string TitleName; //Field offset: 0x28

	public ConfigurePSNEventStreamsRequest() { }

}

