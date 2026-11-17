namespace PlayFab.ClientModels;

public class AndroidDevicePushNotificationRegistrationRequest : PlayFabRequestCommon
{
	public string ConfirmationMessage; //Field offset: 0x18
	public string DeviceToken; //Field offset: 0x20
	public Nullable<bool> SendPushNotificationConfirmation; //Field offset: 0x28

	public AndroidDevicePushNotificationRegistrationRequest() { }

}

