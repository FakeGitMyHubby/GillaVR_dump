namespace PlayFab.EconomyModels;

public class UserGeneratedContentSpecificConfig : PlayFabBaseModel
{
	public List<string> ContentTypes; //Field offset: 0x10
	public List<string> Tags; //Field offset: 0x18

	public UserGeneratedContentSpecificConfig() { }

}

