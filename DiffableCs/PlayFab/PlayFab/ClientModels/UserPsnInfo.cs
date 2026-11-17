namespace PlayFab.ClientModels;

public class UserPsnInfo : PlayFabBaseModel
{
	public Nullable<int> IssuerId; //Field offset: 0x10
	public string PsnAccountId; //Field offset: 0x18
	public string PsnOnlineId; //Field offset: 0x20
	public string PsnSandboxId; //Field offset: 0x28

	public UserPsnInfo() { }

}

