namespace PlayFab.ClientModels;

public class UserGoogleInfo : PlayFabBaseModel
{
	public string GoogleEmail; //Field offset: 0x10
	public string GoogleGender; //Field offset: 0x18
	public string GoogleId; //Field offset: 0x20
	public string GoogleLocale; //Field offset: 0x28
	public string GoogleName; //Field offset: 0x30

	public UserGoogleInfo() { }

}

