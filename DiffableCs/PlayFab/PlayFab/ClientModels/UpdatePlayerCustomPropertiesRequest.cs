namespace PlayFab.ClientModels;

public class UpdatePlayerCustomPropertiesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<int> ExpectedPropertiesVersion; //Field offset: 0x20
	public List<UpdateProperty> Properties; //Field offset: 0x28

	public UpdatePlayerCustomPropertiesRequest() { }

}

