namespace PlayFab.ClientModels;

public class UserXboxInfo : PlayFabBaseModel
{
	public string XboxUserId; //Field offset: 0x10
	public string XboxUserSandbox; //Field offset: 0x18

	public UserXboxInfo() { }

}

