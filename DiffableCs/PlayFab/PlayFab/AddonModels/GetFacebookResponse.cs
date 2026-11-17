namespace PlayFab.AddonModels;

public class GetFacebookResponse : PlayFabResultCommon
{
	public string AppID; //Field offset: 0x20
	public bool Created; //Field offset: 0x28
	public string NotificationEmail; //Field offset: 0x30

	public GetFacebookResponse() { }

}

