namespace Oculus.Platform;

public static class ApplicationLifecycle
{

	public static LaunchDetails GetLaunchDetails() { }

	public static Request<LaunchDetails> GetLaunchDetailsRequest() { }

	public static void LogDeeplinkResult(string trackingId, LaunchResult result) { }

	public static Request LogDeeplinkResultRequest(string trackingId, LaunchResult result) { }

	public static void SetLaunchIntentChangedNotificationCallback(Callback<string> callback) { }

}

