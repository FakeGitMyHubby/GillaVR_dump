namespace PlayFab.MultiplayerModels;

public class CreateRemoteUserResponse : PlayFabResultCommon
{
	public Nullable<DateTime> ExpirationTime; //Field offset: 0x20
	public string Password; //Field offset: 0x30
	public string Username; //Field offset: 0x38

	public CreateRemoteUserResponse() { }

}

