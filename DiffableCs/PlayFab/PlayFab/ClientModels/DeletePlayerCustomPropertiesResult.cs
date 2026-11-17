namespace PlayFab.ClientModels;

public class DeletePlayerCustomPropertiesResult : PlayFabResultCommon
{
	public List<DeletedPropertyDetails> DeletedProperties; //Field offset: 0x20
	public int PropertiesVersion; //Field offset: 0x28

	public DeletePlayerCustomPropertiesResult() { }

}

