namespace PlayFab.ClientModels;

public class DeletePlayerCustomPropertiesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<int> ExpectedPropertiesVersion; //Field offset: 0x20
	public List<string> PropertyNames; //Field offset: 0x28

	public DeletePlayerCustomPropertiesRequest() { }

}

