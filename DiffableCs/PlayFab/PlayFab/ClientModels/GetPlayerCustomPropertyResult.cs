namespace PlayFab.ClientModels;

public class GetPlayerCustomPropertyResult : PlayFabResultCommon
{
	public int PropertiesVersion; //Field offset: 0x20
	public CustomPropertyDetails Property; //Field offset: 0x28

	public GetPlayerCustomPropertyResult() { }

}

