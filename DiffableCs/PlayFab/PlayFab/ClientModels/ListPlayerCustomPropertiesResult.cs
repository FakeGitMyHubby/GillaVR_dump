namespace PlayFab.ClientModels;

public class ListPlayerCustomPropertiesResult : PlayFabResultCommon
{
	public List<CustomPropertyDetails> Properties; //Field offset: 0x20
	public int PropertiesVersion; //Field offset: 0x28

	public ListPlayerCustomPropertiesResult() { }

}

