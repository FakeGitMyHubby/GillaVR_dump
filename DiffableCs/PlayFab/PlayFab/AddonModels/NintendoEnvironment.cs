namespace PlayFab.AddonModels;

public class NintendoEnvironment : PlayFabBaseModel
{
	public string ClientID; //Field offset: 0x10
	public string ClientSecret; //Field offset: 0x18
	public string ID; //Field offset: 0x20

	public NintendoEnvironment() { }

}

