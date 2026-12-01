namespace Photon.Voice;

public interface IAudioPusher`1 : PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest>, T
{

	public void SetCallback(Action<T[]> callback, ObjectFactory<T[], int> bufferFactory, int optimalFrameSize) { }

}

