namespace PlayFab.CloudScriptModels;

public class PushNotificationRegistrationModel : PlayFabBaseModel
{
	public string NotificationEndpointARN; //Field offset: 0x10
	public Nullable<PushNotificationPlatform> Platform; //Field offset: 0x18

	public PushNotificationRegistrationModel() { }

}

