namespace PlayFab.MultiplayerModels;

public class Secret : PlayFabBaseModel
{
	public Nullable<DateTime> ExpirationDate; //Field offset: 0x10
	public string Name; //Field offset: 0x20
	public string Value; //Field offset: 0x28

	public Secret() { }

}

